using DotNetty.Buffers;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace ProxyClient
{
    /// <summary>
    /// 接收并处理代理服务器发来的 ProxyMessage 消息，包含连接、断开和数据转发三类。
    /// </summary>
    public class ClientChannelHandler : SimpleChannelInboundHandler<ProxyMessage>
    {
        private readonly Bootstrap _bootstrap;             // 用于连接真实服务器
        private readonly Bootstrap _proxyBootstrap;        // 用于获取空闲代理通道
        private readonly IChannelStatusListener _channelStatusListener;
        private readonly EndPoint _serverAddress;          // 代理服务器地址

        private readonly Dictionary<byte, IProxyMessageHandler> _handlers; // 消息处理器映射表

        public ClientChannelHandler(EndPoint serverAddress, Bootstrap bootstrap, Bootstrap proxyBootstrap, PooledByteBufferAllocator pooledAllocator, IChannelStatusListener channelStatusListener)
        {
            _serverAddress = serverAddress;
            _bootstrap = bootstrap;
            _proxyBootstrap = proxyBootstrap;
            _channelStatusListener = channelStatusListener;

            // 注册不同类型的消息处理器
            _handlers = new Dictionary<byte, IProxyMessageHandler>
            {
                [ProxyMessage.TYPE_CONNECT] = new ConnectHandler(_bootstrap, _proxyBootstrap, _serverAddress),
                [ProxyMessage.TYPE_DISCONNECT] = new DisconnectHandler(),
                [ProxyMessage.P_TYPE_TRANSFER] = new TransferHandler(),
            };
        }

        /// <summary>
        /// 接收 ProxyMessage 后根据类型分发给对应处理器。
        /// </summary>
        protected override void ChannelRead0(IChannelHandlerContext ctx, ProxyMessage msg)
        {
            if (_handlers.TryGetValue(msg.Type, out var handler))
            {
                handler.Handle(ctx, msg);
            }
            else
            {
                Log.Debug($"未知的 ProxyMessage 类型: {msg.Type} 不处理");
            }
        }

        /// <summary>
        /// 写状态变化时调整真实通道 AutoRead 设置。
        /// </summary>
        public override void ChannelWritabilityChanged(IChannelHandlerContext ctx)
        {
            var realServerChannel = ctx.Channel.GetAttribute(Constants.NEXT_CHANNEL).Get();
            if (realServerChannel != null)
            {
                realServerChannel.Configuration.SetOption(ChannelOption.AutoRead, ctx.Channel.IsWritable);
            }
            base.ChannelWritabilityChanged(ctx);
        }

        /// <summary>
        /// 通道断开时清理资源并通知上层容器。
        /// </summary>
        public override void ChannelInactive(IChannelHandlerContext ctx)
        {
            if (ClientChannelManager.CmdChannel == ctx.Channel)
            {
                ClientChannelManager.CmdChannel = null;
                ClientChannelManager.ClearRealServerChannels();
                _channelStatusListener.ChannelInactive(ctx);
            }
            else
            {
                var realServerChannel = ctx.Channel.GetAttribute(Constants.NEXT_CHANNEL).Get();
                if (realServerChannel != null && realServerChannel.Active)
                {
                    realServerChannel.CloseAsync();
                }
            }
            ClientChannelManager.RemoveProxyChannel(ctx.Channel);
            base.ChannelInactive(ctx);
        }

        /// <summary>
        /// 异常捕获，打印日志并继续传递。
        /// </summary>
        public override void ExceptionCaught(IChannelHandlerContext ctx, Exception ex)
        {
            Log.Error("通道异常", ex);
            base.ExceptionCaught(ctx, ex);
        }
    }

    /// <summary>
    /// ProxyMessage 类型处理器接口。
    /// </summary>
    public interface IProxyMessageHandler
    {
        void Handle(IChannelHandlerContext ctx, ProxyMessage msg);
    }

    /// <summary>
    /// 数据转发处理器：将 ProxyMessage 中的数据写入真实服务器。
    /// </summary>
    public class TransferHandler : IProxyMessageHandler
    {
        public void Handle(IChannelHandlerContext ctx, ProxyMessage msg)
        {
            var realChannel = ctx.Channel.GetAttribute(Constants.NEXT_CHANNEL).Get();
            if (realChannel != null && msg.Data != null)
            {
                var buf = Unpooled.WrappedBuffer(msg.Data);
                realChannel.WriteAndFlushAsync(buf.Retain());
            }
        }
    }

    /// <summary>
    /// 断开处理器：关闭真实通道并归还代理通道。
    /// </summary>
    public class DisconnectHandler : IProxyMessageHandler
    {
        public void Handle(IChannelHandlerContext ctx, ProxyMessage msg)
        {
            var realChannel = ctx.Channel.GetAttribute(Constants.NEXT_CHANNEL).Get();
            if (realChannel != null)
            {
                ctx.Channel.GetAttribute(Constants.NEXT_CHANNEL).Remove();
                ClientChannelManager.ReturnProxyChannel(ctx.Channel);
                realChannel.WriteAndFlushAsync(Unpooled.Empty).ContinueWith(_ => realChannel.CloseAsync());
            }
        }
    }

    /// <summary>
    /// 连接处理器：连接目标真实服务器并建立代理转发链路。
    /// </summary>
    public class ConnectHandler : IProxyMessageHandler
    {
        private readonly Bootstrap _bootstrap;
        private readonly Bootstrap _proxyBootstrap;
        private readonly EndPoint _serverAddress;

        public ConnectHandler(Bootstrap bootstrap, Bootstrap proxyBootstrap, EndPoint serverAddress)
        {
            _bootstrap = bootstrap;
            _proxyBootstrap = proxyBootstrap;
            _serverAddress = serverAddress;
        }

        public void Handle(IChannelHandlerContext ctx, ProxyMessage msg)
        {
            var parts = msg.Uri?.Split(':');
            if (parts?.Length != 3 || !int.TryParse(parts[2], out int port))
            {
                Log.Error($"无效的连接请求 URI: {msg.Uri}");
                return;
            }

            var userId = parts[0];
            var ip = parts[1];
            var cmdChannel = ctx.Channel;
            var clientKey = ClientChannelManager.GetClientKey();
            var endpoint = EndPointHelper.CreateEndPoint(ip, port);
            Log.Info($"请求转发 {ip}:{port}");

            _bootstrap.ConnectAsync(endpoint).ContinueWith(connectTask =>
            {
                ThreadPool.QueueUserWorkItem(_ => HandleConnectResult(connectTask, cmdChannel, userId, clientKey));
            });
        }

        private void HandleConnectResult(Task<IChannel> task, IChannel cmdChannel, string userId, string clientKey)
        {
            if (task.IsCompletedSuccessfully)
            {
                var realChannel = task.Result;
                realChannel.Configuration.SetOption(ChannelOption.AutoRead, false);
                realChannel.Configuration.SetOption(ChannelOption.Allocator, PooledByteBufferAllocator.Default);

                ClientChannelManager.BorrowProxyChannel(_proxyBootstrap, _serverAddress,
                    proxyChannel =>
                    {
                        proxyChannel.GetAttribute(Constants.NEXT_CHANNEL).Set(realChannel);
                        realChannel.GetAttribute(Constants.NEXT_CHANNEL).Set(proxyChannel);

                        var connectMsg = new ProxyMessage
                        {
                            Type = ProxyMessage.TYPE_CONNECT,
                            Uri = $"{userId}@{clientKey}"
                        };
                        proxyChannel.WriteAndFlushAsync(connectMsg);

                        realChannel.Configuration.SetOption(ChannelOption.AutoRead, true);
                        ClientChannelManager.AddRealServerChannel(userId, realChannel);
                        ClientChannelManager.SetRealServerChannelUserId(realChannel, userId);
                    },
                    ex =>
                    {
                        Log.Error("获取代理通道失败", ex);
                        realChannel?.CloseAsync();
                        cmdChannel.WriteAndFlushAsync(new ProxyMessage
                        {
                            Type = ProxyMessage.TYPE_DISCONNECT,
                            Uri = userId
                        });
                    });
            }
            else
            {
                Log.Error($"连接真实服务器失败: {task.Exception?.GetBaseException()?.Message}");
                cmdChannel.WriteAndFlushAsync(new ProxyMessage
                {
                    Type = ProxyMessage.TYPE_DISCONNECT,
                    Uri = userId
                });
            }
        }
    }
}
