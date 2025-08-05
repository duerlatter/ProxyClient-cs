using System.IO.Pipes;

namespace ProxyClient
{
    internal static class Program
    {
        private const string MutexName = "Global\\ProxyClient_SingleInstance";
        private const string PipeName = "ProxyClient_SingleInstance_Pipe";

        [STAThread]
        static void Main()
        {
            bool createdNew;
            using Mutex mutex = new(true, MutexName, out createdNew);

            if (!createdNew)
            {
                // 向已有实例发送“显示窗口”请求
                try
                {
                    using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
                    client.Connect(1000); // 连接主实例
                    using var writer = new StreamWriter(client);
                    writer.WriteLine("show");
                    writer.Flush();
                }
                catch { }

                return;
            }

            // 启动主实例并监听“唤醒请求”
            ApplicationConfiguration.Initialize();
            var form = new MainForm();
            StartPipeListener(form);
            Application.Run(form);
        }

        /// <summary>
        /// 启动命名管道监听，接收“显示窗口”命令。
        /// </summary>
        private static void StartPipeListener(MainForm form)
        {
            Task.Run(() =>
            {
                try
                {
                    using var server = new NamedPipeServerStream(PipeName, PipeDirection.In);
                    using var reader = new StreamReader(server);
                    while (true)
                    {
                        server.WaitForConnection();
                        var command = reader.ReadLine();
                        if (command == "show")
                        {
                            form.Invoke(() =>
                            {
                                form.ShowMainWindowFromTray();
                            });
                        }

                        server.Disconnect(); // 准备接收下一个请求
                    }
                }
                catch (Exception ex)
                {
                    // 可加日志
                }
            });
        }
    }
}
