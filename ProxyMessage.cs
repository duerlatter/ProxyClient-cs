using System;
using System.Text;

namespace ProxyClient
{
    /// <summary>
    /// 表示客户端与代理服务器之间传输的消息结构。
    /// </summary>
    [Serializable]
    public class ProxyMessage
    {
        /// <summary> 心跳消息类型（客户端定期发送以保持连接） </summary>
        public const byte TYPE_HEARTBEAT = 0x07;

        /// <summary> 认证消息类型，用于客户端登录时携带 clientKey 认证身份 </summary>
        public const byte C_TYPE_AUTH = 0x01;

        /// <summary> 请求代理端建立与目标服务器的连接 </summary>
        public const byte TYPE_CONNECT = 0x03;

        /// <summary> 通知代理断开与目标服务器的连接 </summary>
        public const byte TYPE_DISCONNECT = 0x04;

        /// <summary> 用于传输真实服务器的数据（转发数据） </summary>
        public const byte P_TYPE_TRANSFER = 0x05;

        /// <summary> 当前消息的类型（对应上述常量之一） </summary>
        public byte Type { get; set; }

        /// <summary> 消息流水号（可用于日志追踪或消息唯一标识） </summary>
        public long SerialNumber { get; set; }

        /// <summary>
        /// URI 字段，含义依赖于消息类型：
        /// - TYPE_CONNECT: 形如 "userId:host:port"
        /// - TYPE_DISCONNECT / TYPE_TRANSFER: 为 userId
        /// - C_TYPE_AUTH: 为 clientKey
        /// </summary>
        public string Uri { get; set; }

        /// <summary> 消息体内容（用于携带认证、传输等实际字节数据） </summary>
        public byte[] Data { get; set; }

        /// <summary>
        /// 输出消息调试信息（用于打印日志）
        /// </summary>
        public override string ToString()
        {
            var dataStr = Data != null ? BitConverter.ToString(Data) : "null";
            return $"ProxyMessage [Type={Type}, SerialNumber={SerialNumber}, Uri={Uri}, Data={dataStr}]";
        }
    }
}
