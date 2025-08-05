using DotNetty.Common.Utilities;
using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 用于存放全局常量，尤其是 DotNetty 通道中的属性键（AttributeKey），
    /// 这些键用于在 Channel 上设置和获取附加的上下文信息。
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// 下一个通道的属性键。
        /// 一般用于绑定两个通道，例如代理通道与真实服务器通道之间的映射关系。
        /// 使用方式：channel.GetAttribute(NEXT_CHANNEL).Set(targetChannel);
        /// </summary>
        public static readonly AttributeKey<IChannel> NEXT_CHANNEL = AttributeKey<IChannel>.ValueOf("nxt_channel");

        /// <summary>
        /// 用户 ID 的属性键。
        /// 在通道中记录当前连接所属的 userId，通常用于标识客户端或连接用户。
        /// 使用方式：channel.GetAttribute(USER_ID).Set("user123");
        /// </summary>
        public static readonly AttributeKey<string> USER_ID = AttributeKey<string>.ValueOf("user_id");

    }
}
