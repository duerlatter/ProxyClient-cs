using System.Runtime.InteropServices;

namespace ProxyClient.Utils
{
    public static class ClipboardHelper
    {
        /// <summary>
        /// 安全设置剪贴板文本，默认重试 3 次，每次延迟 100ms
        /// </summary>
        public static bool SafeSetText(string text, int retryCount = 3, int retryDelayMs = 100)
        {
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    Clipboard.SetText(text);
                    return true;
                }
                catch (ExternalException)
                {
                    Thread.Sleep(retryDelayMs); // 剪贴板可能被占用
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"剪贴板写入异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }

            return false;
        }

        /// <summary>
        /// 安全读取剪贴板文本，默认重试 3 次
        /// </summary>
        public static string SafeGetText(int retryCount = 3, int retryDelayMs = 100)
        {
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    return Clipboard.GetText();
                }
                catch (ExternalException)
                {
                    Thread.Sleep(retryDelayMs);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"剪贴板读取异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }

            return string.Empty;
        }
    }
}
