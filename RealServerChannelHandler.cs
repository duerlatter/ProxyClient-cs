using DotNetty.Buffers;
using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 处理与真实服务器之间的数据通道，负责接收真实服务器数据并转发给代理服务器。
    /// </summary>
    public class RealServerChannelHandler : SimpleChannelInboundHandler<IByteBuffer>
    {
        public RealServerChannelHandler()
        {
        }

        /// <summary>
        /// 当接收到真实服务器发送的字节数据时调用。
        /// </summary>
        /// <param name="ctx">通道上下文</param>
        /// <param name="buf">接收到的数据缓冲区</param>
        protected override void ChannelRead0(IChannelHandlerContext ctx, IByteBuffer buf)
        {
            Log.Debug($"Received data from real server, readable bytes: {buf.ReadableBytes}");

            var realServerChannel = ctx.Channel;
            // 通过属性获取对应的代理通道
            var proxyChannel = realServerChannel.GetAttribute(Constants.NEXT_CHANNEL).Get();

            if (proxyChannel == null)
            {
                // 如果没有绑定的代理通道，关闭当前通道以释放资源
                ctx.CloseAsync();
                return;
            }

            // 从缓冲区读取全部字节
            var bytes = new byte[buf.ReadableBytes];
            buf.ReadBytes(bytes);

            Log.Debug("连接 成功");

            // 获取真实服务器通道对应的用户ID
            var userId = ClientChannelManager.GetRealServerChannelUserId(realServerChannel);

            // 构造转发给代理服务器的 ProxyMessage，类型为数据传输
            var proxyMessage = new ProxyMessage
            {
                Type = ProxyMessage.P_TYPE_TRANSFER,
                Uri = userId,
                Data = bytes
            };

            // 异步写入代理通道，转发真实服务器数据
            proxyChannel.WriteAndFlushAsync(proxyMessage);
            Log.Debug($"Write data to proxy server, RealServerChannel: {realServerChannel}, ProxyChannel: {proxyChannel}");
        }

        /// <summary>
        /// 当真实服务器通道断开时调用，负责清理相关资源并通知代理通道。
        /// </summary>
        public override void ChannelInactive(IChannelHandlerContext ctx)
        {
            var realServerChannel = ctx.Channel;

            // 根据通道获取对应的用户ID
            var userId = ClientChannelManager.GetRealServerChannelUserId(realServerChannel);

            // 从管理器中移除该用户对应的真实服务器通道
            ClientChannelManager.RemoveRealServerChannel(userId);

            // 获取对应的代理通道
            var proxyChannel = realServerChannel.GetAttribute(Constants.NEXT_CHANNEL).Get();

            if (proxyChannel != null)
            {
                Log.Debug($"ChannelInactive, RealServerChannel: {realServerChannel}");

                // 构造断开连接通知消息发送给代理服务器
                var proxyMessage = new ProxyMessage
                {
                    Type = ProxyMessage.TYPE_DISCONNECT,
                    Uri = userId
                };
                proxyChannel.WriteAndFlushAsync(proxyMessage);
            }

            base.ChannelInactive(ctx);
        }

        /// <summary>
        /// 当通道可写状态发生变化时，联动设置对应代理通道的读取开关，防止写缓冲区堆积。
        /// </summary>
        public override void ChannelWritabilityChanged(IChannelHandlerContext ctx)
        {
            var realServerChannel = ctx.Channel;
            var proxyChannel = realServerChannel.GetAttribute(Constants.NEXT_CHANNEL).Get();

            if (proxyChannel != null)
            {
                // 根据真实服务器通道的写状态，开启或关闭代理通道的读取
                proxyChannel.Configuration.SetOption(ChannelOption.AutoRead, realServerChannel.IsWritable);
            }

            base.ChannelWritabilityChanged(ctx);
        }

        /// <summary>
        /// 处理异常，记录日志，并继续抛出异常。
        /// </summary>
        public override void ExceptionCaught(IChannelHandlerContext ctx, Exception exception)
        {
            Log.Error("Exception caught", exception);
            base.ExceptionCaught(ctx, exception);
        }
    }
}
