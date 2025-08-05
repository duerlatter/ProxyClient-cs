using Microsoft.Win32;
using ProxyClient.Controls;
using System.Runtime.InteropServices;
using ProxyClient.Utils;

namespace ProxyClient
{
    public partial class MainForm : Form
    {

        // serverHost
        private string serverHost;
        //private const string serverHost = "10.1.80.199";

        // serverPort
        private int serverPort;

        private ProxyClientContainer _proxyClientContainer;

        private const int MaxLogLines = 1000;
        // 状态点控件，用于显示连接状态等信息
        private StatusDot statusDot;

        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Log.CurrentLevel = LogLevel.Info; // 设置日志等级为 Info
            Log.SetLogAction(AppendLog); // 绑定日志
            LoadOrCreateConfig(); // <--- 加载或创建配置
            string uuid = ClientChannelManager.GetClientKey(); // 获取客户端唯一标识
            txtUuid.Text = uuid; // 设置到界面

            InitStatusDot();
            Log.Info($"程序启动完成，UUID：{uuid}");

            _proxyClientContainer = new ProxyClientContainer(serverHost, serverPort, statusDot);
            _proxyClientContainer.Start();
            Log.Info($"代理客户端启动");
        }

        private void InitStatusDot()
        {
            statusDot = new StatusDot
            {
                Location = new Point(365, 25),  // 自定义位置
                Status = DotStatus.Offline     // 设置初始状态
            };
            this.Controls.Add(statusDot);
        }

        private void BtnCopyUuid_Click(object sender, EventArgs e)
        {
            if (ClipboardHelper.SafeSetText(txtUuid.Text))
            {
                Log.Info("成功复制 UUID");
            }
            else
            {
                Log.Warn("复制 UUID 失败");
            }
        }

        public void ShowMainWindowFromTray()
        {
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;

            Show();
            Activate();
            BringToFront();
        }

        private void BtnCopyLog_Click(object sender, EventArgs e)
        {
            if (ClipboardHelper.SafeSetText(txtLog.Text))
            {
                Log.Info("成功复制日志");
            }
            else
            {
                Log.Warn("复制日志失败");
            }
        }

        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
            Log.Info("已清空日志");
        }

        private void BtnHide_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void NotifyIcon_DoubleClick(object sender, EventArgs e)
        {
            ShowMainWindowFromTray();
        }

        // 退出程序
        private void NotifyIcon_Click(object sender, EventArgs e)
        {
            Log.Info("托盘菜单点击：退出程序");
            _proxyClientContainer?.Stop(); // 停止代理客户端
            notifyIcon.Visible = false;
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Log.Info("用户点击右上角关闭，隐藏到托盘");
                e.Cancel = true;
                Hide();
            }
            else
            {
                Log.Info("程序即将关闭");
            }
        }

        /// <summary>
        /// 写入日志到 txtLog 控件，并限制最大行数
        /// </summary>
        public void AppendLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(() => AppendLog(message));
                return;
            }

            txtLog.AppendText(message + Environment.NewLine);

            // 限制最大行数
            var lines = txtLog.Lines;
            if (lines.Length > MaxLogLines)
            {
                // 仅保留最后 MaxLogLines 行
                var trimmedLines = lines.Skip(lines.Length - MaxLogLines).ToArray();
                txtLog.Lines = trimmedLines;
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }



        private void menuItemExit_Click(object sender, EventArgs e)
        {
            NotifyIcon_Click(sender, e);
        }

        private void menuItemShow_Click(object sender, EventArgs e)
        {
            NotifyIcon_DoubleClick(sender, e);
        }

        private void toolStripMenuItemAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "本代理客户端用于内网穿透的客户端。\n\n" +
                "请保持客户端持续运行，以确保可以使用内网网络。\n\n" ,
                "关于代理客户端",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

        }

        private void toolStripMenuItemAutoStart_Click(object sender, EventArgs e)
        {
            try
            {
                string appName = "ZhongceProxyClient";
                string appPath = Application.ExecutablePath;

                RegistryKey rk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);

                if (rk.GetValue(appName) == null)
                {
                    rk.SetValue(appName, $"\"{appPath}\""); // 加双引号处理带空格路径
                    MessageBox.Show("已设置为开机自启动", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    rk.DeleteValue(appName);
                    MessageBox.Show("已取消开机自启动", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 安全设置剪贴板文本，避免剪贴板占用导致异常
        /// </summary>
        private void SafeSetClipboardText(string text)
        {
            int retryCount = 3;
            int delayMs = 100;

            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    Clipboard.SetText(text);
                    return; // 成功则退出
                }
                catch (ExternalException)
                {
                    Thread.Sleep(delayMs); // 剪贴板可能被占用，稍后再试
                }
            }

            MessageBox.Show("复制失败，剪贴板可能被占用。请稍后再试。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LoadOrCreateConfig()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");
            var ini = new IniFile(configPath);

            if (!ini.Exists())
            {
                ini.Write("Proxy", "ServerHost", "192.168.0.1");
                ini.Write("Proxy", "ServerPort", "4900");
                Log.Info("未找到配置文件，已创建默认 config.ini");
            }

            serverHost = ini.Read("Proxy", "ServerHost", "192.168.0.1");
            if (!int.TryParse(ini.Read("Proxy", "ServerPort", "4900"), out serverPort))
            {
                serverPort = 4900;
                Log.Warn("端口格式错误，已使用默认端口 4900");
            }

            Log.Info($"配置读取成功：Host={serverHost}, Port={serverPort}");
        }

    }
}
