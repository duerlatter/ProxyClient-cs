using DotNetty.Buffers;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;
using ProxyClient.Controls;
using System.Net;

namespace ProxyClient
{
    /// <summary>
    /// 代理客户端容器，负责管理与代理服务器的连接及重连机制，
    /// 并初始化 DotNetty 的 Bootstrap（代理通道） 和 RealServerBootstrap（真实服务器通道）。
    /// </summary>
    public class ProxyClientContainer : IChannelStatusListener
    {
        private readonly IEventLoopGroup _workerGroup; // Netty 事件循环组，处理所有网络事件
        private readonly Bootstrap _bootstrap;         // 用于连接代理服务器的 Bootstrap
        private readonly Bootstrap _realServerBootstrap; // 用于连接真实服务器的 Bootstrap

        // 重连递减
        private static RetryBackoff _retryBackoff = new RetryBackoff();
        // 消息协议的帧长度解码参数配置
        private static int MAX_FRAME_LENGTH = 2 * 1024 * 1024;   // 最大帧长度
        private static int LENGTH_FIELD_OFFSET = 0;              // 长度字段偏移
        private static int LENGTH_FIELD_LENGTH = 4;              // 长度字段长度
        private static int INITIAL_BYTES_TO_STRIP = 4;           // 解码时跳过的字节数（通常跳过长度字段）
        private static int LENGTH_ADJUSTMENT = 0;                // 长度调整值

        // 代理服务器 Host 与端口（用于获取 proxyChannel）
        private readonly EndPoint _ServerAddress;

        private static StatusDot? _StatusDot; // 状态点控件，用于显示连接状态等信息

        private static readonly IEventLoopGroup SharedWorkerGroup = new MultithreadEventLoopGroup(Environment.ProcessorCount * 2);


        /// <summary>
        /// 构造函数，初始化代理客户端和真实服务器客户端的 Bootstrap。
        /// </summary>
        public ProxyClientContainer(string _ServerHost, int _ServerPort, StatusDot statusDot)
        {
            _ServerAddress = EndPointHelper.CreateEndPoint(_ServerHost, _ServerPort);
            _StatusDot = statusDot;
            _workerGroup = SharedWorkerGroup; // 多线程事件循环

            // 自定义 PooledByteBufferAllocator，限制 Arena 数量等参数
            var pooledAllocator = new PooledByteBufferAllocator(
                preferDirect: false,   // false 表示使用托管堆内存，true为直接内存（非托管）
                nHeapArena: 8,         // 堆内存Arena数量，可根据实际CPU核心数调整，减少内存开销
                nDirectArena: 8,       // 直接内存Arena数量
                pageSize: 8192,        // 内存页大小，通常8KB
                maxOrder: 11           // 每个Arena的最大深度，影响最大分配块大小
            );

            // 初始化连接真实服务器的 Bootstrap
            _realServerBootstrap = new Bootstrap();
            _realServerBootstrap.Group(_workerGroup)
                .Channel<TcpSocketChannel>()
                .Option(ChannelOption.TcpNodelay, true)
                .Option(ChannelOption.Allocator, pooledAllocator)
                .Handler(new ActionChannelInitializer<IChannel>(channel =>
                {
                    // 只添加一个 RealServerChannelHandler，用于与真实服务器交互
                    channel.Pipeline.AddLast(new RealServerChannelHandler());
                }));


            // 初始化连接代理服务器的 Bootstrap
            _bootstrap = new Bootstrap();
            _bootstrap.Group(_workerGroup)
                .Channel<TcpSocketChannel>()
                .Option(ChannelOption.TcpNodelay, true)
                .Option(ChannelOption.Allocator, pooledAllocator)
                .Handler(new ActionChannelInitializer<IChannel>(channel =>
                {
                    // 解码器、编码器、心跳检查器、主处理器依次加入 pipeline
                    channel.Pipeline.AddLast(new ProxyMessageDecoder(MAX_FRAME_LENGTH, LENGTH_FIELD_OFFSET, LENGTH_FIELD_LENGTH, LENGTH_ADJUSTMENT, INITIAL_BYTES_TO_STRIP));
                    channel.Pipeline.AddLast(new ProxyMessageEncoder());
                    channel.Pipeline.AddLast(new IdleCheckHandler(IdleCheckHandler.READ_IDLE_TIME, IdleCheckHandler.WRITE_IDLE_TIME - 10, 0));
                    channel.Pipeline.AddLast(new ClientChannelHandler(_ServerAddress, _realServerBootstrap, _bootstrap, pooledAllocator, this));
                }));
        }

        /// <summary>
        /// 启动连接代理服务器
        /// </summary>
        public void Start()
        {
            ConnectProxyServer();
        }

        /// <summary>
        /// 发起连接代理服务器的异步操作
        /// </summary>
        private void ConnectProxyServer()
        {
            _bootstrap.ConnectAsync(_ServerAddress).ContinueWith(task =>
            {
                if (task.IsCompletedSuccessfully)
                {
                    var channel = task.Result;
                    var clientKey = ClientChannelManager.GetClientKey();

                    // 设置命令通道
                    ClientChannelManager.CmdChannel = channel;

                    // 向代理服务器发送认证信息
                    var proxyMessage = new ProxyMessage
                    {
                        Type = ProxyMessage.C_TYPE_AUTH,
                        Uri = clientKey
                    };

                    Log.Debug($"ProxyClientContainer [防御检查] 写入通道: {channel}, 是否为 cmdChannel: {channel == ClientChannelManager.CmdChannel}");
                    channel.WriteAndFlushAsync(proxyMessage);

                    // 重置重连等待时间
                    _retryBackoff.Reset();
                    Log.Info($"连接代理服务器成功，clientKey: {clientKey}");
                    UpdateStatus(DotStatus.Running);
                    _StatusDot.Invoke((MethodInvoker)(() => _StatusDot.Status = DotStatus.Running));

                }
                else
                {
                    UpdateStatus(DotStatus.Offline);
                    // 异步等待重试，避免阻塞线程
                    _ = Task.Run(async () =>
                    {
                        await _retryBackoff.WaitAndBackoffAsync();
                        ConnectProxyServer();
                    });
                }
            });
        }

        /// <summary>
        /// 优雅关闭所有工作线程
        /// </summary>
        public void Stop()
        {
            _workerGroup.ShutdownGracefullyAsync();
        }

        /// <summary>
        /// 当代理通道断开时回调，执行重连逻辑。
        /// </summary>
        public void ChannelInactive(IChannelHandlerContext ctx)
        {
            // 异步启动任务，不阻塞当前线程
            _ = Task.Run(async () =>
            {
                await _retryBackoff.WaitAndBackoffAsync();
                ConnectProxyServer();
            });
        }

        private void UpdateStatus(DotStatus status)
        {
            if (_StatusDot?.InvokeRequired == true)
            {
                _StatusDot.Invoke((MethodInvoker)(() => _StatusDot.Status = status));
            }
            else
            {
                _StatusDot.Status = status;
            }
        }
    }
}
