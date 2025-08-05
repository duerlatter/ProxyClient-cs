using System;
using System.Text;
using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;

namespace ProxyClient
{
    /// <summary>
    /// 负责将字节流解码为 ProxyMessage 对象，基于长度字段拆包处理，避免粘包和拆包问题。
    /// </summary>
    public class ProxyMessageDecoder : LengthFieldBasedFrameDecoder
    {
        // 消息中各字段的字节长度
        private const int TypeSize = 1;           // 消息类型占1字节
        private const int SerialNumberSize = 8;   // 消息流水号占8字节（long类型）
        private const int UriLengthSize = 1;      // Uri长度字段占1字节

        public ProxyMessageDecoder(int maxFrameLength, int lengthFieldOffset, int lengthFieldLength, int lengthAdjustment, int initialBytesToStrip)
            : base(maxFrameLength, lengthFieldOffset, lengthFieldLength, lengthAdjustment, initialBytesToStrip)
        {
        }

        /// <summary>
        /// 解码方法，从输入字节缓冲区中读取数据，组装成 ProxyMessage 对象。
        /// </summary>
        protected override object Decode(IChannelHandlerContext context, IByteBuffer input)
        {
            // 粗略判断至少有4字节长度字段可读，否则等待更多数据
            if (input.ReadableBytes < 4)
            {
                return null;
            }

            // 读取但不移动读指针，查看长度字段内容，用于调试日志
            int length = input.GetInt(input.ReaderIndex);
            Log.Debug($"Raw length field: 0x{length:X} ({length})");

            // 调用基类实现自动拆包粘包，返回一帧完整数据
            IByteBuffer frame = (IByteBuffer)base.Decode(context, input);
            if (frame == null)
            {
                // 数据不足时返回null，等待更多数据到达
                return null;
            }

            Log.Debug($"Frame readable bytes: {frame.ReadableBytes}");

            // 读取第一个字节作为消息类型，但不移动读指针
            byte type = frame.GetByte(frame.ReaderIndex);
            Log.Debug($"Type byte: {type}");

            // 检查帧中是否至少包含 Type + SerialNumber + UriLength 字段
            if (frame.ReadableBytes < TypeSize + SerialNumberSize + UriLengthSize)
            {
                // 数据长度不足，暂时不处理，等待更多数据
                return null;
            }

            // 开始组装 ProxyMessage 对象
            ProxyMessage msg = new ProxyMessage();

            // 读取消息类型（1字节）
            msg.Type = frame.ReadByte();

            // 读取消息流水号（8字节）
            msg.SerialNumber = frame.ReadLong();

            // 读取 URI 字段长度（1字节）
            byte uriLength = frame.ReadByte();

            // 如果 URI 长度大于0，读取对应长度的 UTF8 字符串
            if (uriLength > 0)
            {
                if (frame.ReadableBytes < uriLength)
                {
                    // 声明的 URI 长度超过剩余字节数，异常返回null等待更多数据
                    return null;
                }
                byte[] uriBytes = new byte[uriLength];
                frame.ReadBytes(uriBytes);
                msg.Uri = Encoding.UTF8.GetString(uriBytes);
            }
            else
            {
                // URI 长度为0，则设置为空字符串
                msg.Uri = string.Empty;
            }

            // 剩余全部字节视为消息体 Data
            int dataLength = frame.ReadableBytes;
            if (dataLength > 0)
            {
                byte[] data = new byte[dataLength];
                frame.ReadBytes(data);
                msg.Data = data;
            }
            else
            {
                msg.Data = Array.Empty<byte>();
            }

            // 不需要主动释放frame，DotNetty自动管理

            // 返回解码后的 ProxyMessage 对象
            return msg;
        }
    }
}
