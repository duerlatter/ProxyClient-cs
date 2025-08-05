namespace ProxyClient
{
    /// <summary>
    /// 全局日志工具类，用于输出不同级别的日志信息。
    /// 支持设置日志输出级别和自定义日志输出方式（如显示到 UI）。
    /// </summary>
    public static class Log
    {
        /// <summary>
        /// 当前日志输出等级，只有等级小于等于此设置的日志才会输出。
        /// 默认等级为 Debug（输出所有日志）。
        /// </summary>
        public static LogLevel CurrentLevel { get; set; } = LogLevel.Debug;

        // 委托变量，用于将日志内容传递给外部（例如主窗口 UI）
        private static Action<string> _logAction;

        /// <summary>
        /// 设置日志输出的回调函数，允许外部接收日志文本（如在界面显示）。
        /// </summary>
        public static void SetLogAction(Action<string> logAction)
        {
            _logAction = logAction;
        }

        /// <summary>
        /// 输出调试级别日志（仅当当前等级 <= Debug 时生效）。
        /// </summary>
        public static void Debug(string message)
        {
            if (CurrentLevel > LogLevel.Debug) return;
            WriteLog("DEBUG", message, true);
        }

        /// <summary>
        /// 输出信息级别日志（仅当当前等级 <= Info 时生效）。
        /// </summary>
        public static void Info(string message)
        {
            if (CurrentLevel > LogLevel.Info) return;
            WriteLog("INFO", message, false);
        }

        /// <summary>
        /// 输出警告级别日志（仅当当前等级 <= Warn 时生效）。
        /// </summary>
        public static void Warn(string message)
        {
            if (CurrentLevel > LogLevel.Warn) return;
            WriteLog("WARN", message, false);
        }

        /// <summary>
        /// 输出错误级别日志，支持附带异常信息。
        /// </summary>
        public static void Error(string message, Exception ex = null)
        {
            if (CurrentLevel > LogLevel.Error) return;

            string timePrefix = DateTime.Now.ToString("HH:mm:ss");
            string log = $"{timePrefix} {message}";

            if (CurrentLevel == LogLevel.Debug)
            {
                log = $"{timePrefix} [ERROR] {message}";
            }

            // 输出到控制台
            Console.WriteLine(log);
            if (ex != null)
                Console.WriteLine(ex.ToString());

            // 回调输出（如绑定到窗体日志框）
            _logAction?.Invoke(log);
            if (ex != null)
                _logAction?.Invoke(ex.ToString());
        }

        /// <summary>
        /// 内部通用写日志方法。
        /// 如果是 Debug 模式，显示完整日志等级前缀，否则只输出时间和消息。
        /// </summary>
        private static void WriteLog(string level, string message, bool includeLevel)
        {
            string timePrefix = DateTime.Now.ToString("HH:mm:ss");
            string log;

            if (CurrentLevel == LogLevel.Debug && includeLevel)
            {
                log = $"{timePrefix} [{level}] {message}";
            }
            else
            {
                log = $"{timePrefix} {message}";
            }

            // 输出到控制台
            Console.WriteLine(log);

            // 回调输出
            _logAction?.Invoke(log);
        }
    }
}
