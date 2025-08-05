using DotNetty.Handlers.Timeout;
using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 空闲检测处理器，用于监控通道的读写状态，并在指定时间内无读写时触发事件。
    /// 继承自 DotNetty 的 IdleStateHandler。
    /// </summary>
    public class IdleCheckHandler : IdleStateHandler
    {
        /// <summary>
        /// 用户通道的读空闲时间（单位：秒），超过此时间未收到任何数据视为超时。
        /// 通常用于关闭长期无响应的连接。
        /// </summary>
        public const int USER_CHANNEL_READ_IDLE_TIME = 1200;

        /// <summary>
        /// 通用读空闲时间（单位：秒），例如：命令通道。
        /// </summary>
        public const int READ_IDLE_TIME = 60;

        /// <summary>
        /// 通用写空闲时间（单位：秒），用于发送心跳。
        /// </summary>
        public const int WRITE_IDLE_TIME = 40;

        /// <summary>
        /// 构造函数，配置读写和总空闲时间。
        /// </summary>
        /// <param name="readerIdleTimeSeconds">读空闲时间</param>
        /// <param name="writerIdleTimeSeconds">写空闲时间</param>
        /// <param name="allIdleTimeSeconds">读写全部空闲时间（可为 0）</param>
        public IdleCheckHandler(int readerIdleTimeSeconds, int writerIdleTimeSeconds, int allIdleTimeSeconds)
            : base(TimeSpan.FromSeconds(readerIdleTimeSeconds),
                   TimeSpan.FromSeconds(writerIdleTimeSeconds),
                   TimeSpan.FromSeconds(allIdleTimeSeconds))
        {
        }

        /// <summary>
        /// 空闲事件触发时调用。
        /// 根据空闲类型（读/写）执行相应的操作：
        /// - 写空闲：发送心跳包（ProxyMessage.TYPE_HEARTBEAT）
        /// - 读空闲：认为连接已失效，主动关闭
        /// </summary>
        protected override void ChannelIdle(IChannelHandlerContext context, IdleStateEvent stateEvent)
        {
            if (stateEvent == IdleStateEvent.FirstWriterIdleStateEvent)
            {
                Log.Debug($"Channel write idle: {context.Channel}");

                var heartbeat = new ProxyMessage
                {
                    Type = ProxyMessage.TYPE_HEARTBEAT
                };

                // 写空闲时发送心跳包
                context.Channel.WriteAndFlushAsync(heartbeat).ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        Log.Debug($"心跳发送失败，关闭通道: {context.Channel}");
                        context.CloseAsync();
                    }
                });
            }
            else if (stateEvent == IdleStateEvent.FirstReaderIdleStateEvent)
            {
                // 读空闲时关闭通道，视为无响应
                Log.Warn($"Channel read idle: {context.Channel}");
                context.CloseAsync();
            }

            base.ChannelIdle(context, stateEvent);
        }
    }
}
