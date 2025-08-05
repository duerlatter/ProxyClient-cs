using System.Text;
using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 将 ProxyMessage 对象编码成字节流，按照预定义的消息格式写入 ByteBuffer。
    /// </summary>
    public class ProxyMessageEncoder : MessageToByteEncoder<ProxyMessage>
    {
        // 各字段固定长度（字节数）
        private const int TypeSize = 1;           // 消息类型占1字节
        private const int SerialNumberSize = 8;   // 消息流水号占8字节（long类型）
        private const int UriLengthSize = 1;      // Uri长度字段占1字节

        /// <summary>
        /// 编码方法，将 ProxyMessage 按协议格式写入输出缓冲区。
        /// </summary>
        /// <param name="context">通道上下文</param>
        /// <param name="message">要编码的 ProxyMessage 对象</param>
        /// <param name="output">写入的目标缓冲区</param>
        protected override void Encode(IChannelHandlerContext context, ProxyMessage message, IByteBuffer output)
        {
            // 将 URI 转成 UTF8 字节数组，空字符串则为空数组
            byte[] uriBytes = string.IsNullOrEmpty(message.Uri)
                ? Array.Empty<byte>()
                : Encoding.UTF8.GetBytes(message.Uri);

            // 获取数据体字节数组，如果为空则空数组
            byte[] dataBytes = message.Data ?? Array.Empty<byte>();

            // 计算消息体长度（不包括前面4字节长度字段）:
            // type(1) + serialNumber(8) + uriLength(1) + uriBytes + dataBytes
            int bodyLength = TypeSize + SerialNumberSize + UriLengthSize + uriBytes.Length + dataBytes.Length;

            // 先写入消息长度字段（4字节），表示后续消息体长度，不包含自身长度字段
            output.WriteInt(bodyLength);

            // 按协议顺序写入各字段：
            output.WriteByte(message.Type);           // 消息类型
            output.WriteLong(message.SerialNumber);   // 消息流水号
            output.WriteByte((byte)uriBytes.Length);  // URI长度
            if (uriBytes.Length > 0)
            {
                output.WriteBytes(uriBytes);           // URI内容（UTF8字节）
            }
            if (dataBytes.Length > 0)
            {
                output.WriteBytes(dataBytes);          // 数据体内容
            }
        }
    }
}
