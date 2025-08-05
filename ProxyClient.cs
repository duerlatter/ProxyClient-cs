using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 通道状态监听器接口。
    /// 实现该接口用于监听 DotNetty 通道关闭事件（如 CmdChannel 断开），
    /// 便于执行资源释放、重连等后续操作。
    /// </summary>
    public interface IChannelStatusListener
    {
        /// <summary>
        /// 当通道关闭或失效时回调此方法。
        /// </summary>
        /// <param name="ctx">通道上下文信息</param>
        void ChannelInactive(IChannelHandlerContext ctx);
    }

    /// <summary>
    /// 代理通道借用监听器接口。
    /// 用于异步获取代理通道后的回调处理，如建立连接后绑定、失败时重试。
    /// 实现该接口可解耦 ProxyChannel 获取流程与后续业务逻辑。
    /// </summary>
    public interface IProxyChannelBorrowListener
    {
        /// <summary>
        /// 成功借用代理通道时回调。
        /// </summary>
        /// <param name="channel">已连接的 DotNetty 通道</param>
        void Success(IChannel channel);

        /// <summary>
        /// 借用通道失败时回调。
        /// </summary>
        /// <param name="cause">异常信息</param>
        void Error(Exception cause);
    }
}
