using DotNetty.Buffers;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using System.Collections.Concurrent;
using System.Net;

namespace ProxyClient
{
    /// <summary>
    /// 管理客户端与真实服务器、代理通道之间的映射关系与资源复用逻辑。
    /// </summary>
    public static class ClientChannelManager
    {
        // 保存用户与其真实服务器通道的映射关系（userId -> realServerChannel）
        private static readonly ConcurrentDictionary<string, IChannel> RealServerChannels = new();

        // 代理通道池（复用通道用于降低连接频率）
        private static readonly ConcurrentBag<IChannel> ProxyChannelPool = new();

        // 最大代理通道池容量
        private static readonly int MaxPoolSize = 100;


        // 与代理服务器保持长连接的命令通道（接收控制类 ProxyMessage 消息）
        public static IChannel CmdChannel { get; set; }

        /// <summary>
        /// 借用代理通道，优先复用池中有效通道，否则新建连接。
        /// </summary>
        public static void BorrowProxyChannel(Bootstrap bootstrap, EndPoint address, Action<IChannel> onSuccess, Action<Exception> onError)
        {
            IChannel? channel = null;

            // 尝试循环取出池中可用通道
            while (ProxyChannelPool.TryTake(out channel))
            {
                if (channel != null && channel.Active && channel.Open && channel.IsWritable)
                {
                    // 有效通道，复用返回
                    onSuccess(channel);
                    return;
                }
                else
                {
                    // 无效通道，异步关闭并记录异常，防止资源泄漏
                    channel?.CloseAsync().ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                        {
                            Log.Error("关闭无效代理通道失败", t.Exception);
                        }
                    });
                    // 继续尝试取下一个通道
                }
            }

            // 池中没有有效通道，建立新连接
            bootstrap.ConnectAsync(address).ContinueWith(task =>
            {
                if (task.IsCompletedSuccessfully)
                {
                    onSuccess(task.Result);
                }
                else
                {
                    onError(task.Exception);
                }
            });
        }

        /// <summary>
        /// 将代理通道归还到通道池中，或关闭超出池容量的通道。
        /// </summary>
        public static void ReturnProxyChannel(IChannel proxyChannel)
        {
            if (ProxyChannelPool.Count > MaxPoolSize)
            {
                // 超出最大池容量，异步关闭通道并记录异常，防止资源泄漏
                proxyChannel.CloseAsync().ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        Log.Error("关闭超出容量代理通道失败", t.Exception);
                    }
                });
            }
            else if (proxyChannel.Active)
            {
                // 活跃通道，重置读取自动开关，清理绑定属性后放回池中复用
                proxyChannel.Configuration.SetOption(ChannelOption.AutoRead, true);
                proxyChannel.GetAttribute(Constants.NEXT_CHANNEL).Remove();
                ProxyChannelPool.Add(proxyChannel);
            }
            else
            {
                // 非活跃通道，异步关闭并记录异常，防止资源泄漏
                proxyChannel.CloseAsync().ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        Log.Error("关闭无效代理通道失败", t.Exception);
                    }
                });
            }
        }

        /// <summary>
        /// 移除代理通道（注意：ConcurrentQueue 无法直接移除某个元素）
        /// </summary>
        public static void RemoveProxyChannel(IChannel proxyChannel)
        {
            // 这里示范简单关闭并清理通道资源
            if (proxyChannel != null && proxyChannel.Active)
            {
                proxyChannel.CloseAsync().ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        Log.Error("关闭代理通道失败", t.Exception);
                    }
                });
            }
        }

        /// <summary>
        /// 为真实服务器通道设置用户 ID 属性。
        /// </summary>
        public static void SetRealServerChannelUserId(IChannel realServerChannel, string userId)
        {
            realServerChannel.GetAttribute(Constants.USER_ID).Set(userId);
        }

        /// <summary>
        /// 获取真实服务器通道绑定的用户 ID。
        /// </summary>
        public static string GetRealServerChannelUserId(IChannel realServerChannel)
        {
            return realServerChannel.GetAttribute(Constants.USER_ID).Get();
        }

        /// <summary>
        /// 添加一个用户对应的真实服务器通道。
        /// </summary>
        public static void AddRealServerChannel(string userId, IChannel realServerChannel)
        {
            RealServerChannels[userId] = realServerChannel;
        }

        /// <summary>
        /// 移除用户与真实服务器通道的映射关系。
        /// </summary>
        public static IChannel RemoveRealServerChannel(string userId)
        {
            if (userId == null)
            {
                return null;
            }
            RealServerChannels.TryRemove(userId, out var channel);
            return channel;
        }

        /// <summary>
        /// 清空所有真实服务器通道并关闭对应连接（一般用于命令通道断开时）。
        /// </summary>
        public static void ClearRealServerChannels()
        {
            foreach (var kvp in RealServerChannels)
            {
                var ch = kvp.Value;
                if (ch.Active)
                {
                    // 异步关闭真实服务器连接并记录异常，防止资源泄漏
                    ch.CloseAsync().ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                        {
                            Log.Error("关闭真实服务器通道失败", t.Exception);
                        }
                    });
                }
            }
            RealServerChannels.Clear();
        }

        /// <summary>
        /// 获取当前客户端的唯一标识 UUID。
        /// </summary>
        public static string GetClientKey()
        {
            return MachineCodeProvider.GetMachineCode();
        }
    }
}
