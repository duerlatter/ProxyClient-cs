namespace ProxyClient
{
    /// <summary>
    /// 日志等级枚举，用于控制日志输出的粒度。
    /// 数值越小，日志输出越详细。
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 调试级别日志，包含最详细的程序运行信息，主要用于开发阶段。
        /// </summary>
        Debug = 1,

        /// <summary>
        /// 信息级别日志，记录关键业务流程或正常操作信息。
        /// </summary>
        Info = 2,

        /// <summary>
        /// 警告级别日志，表示可能会影响程序但不致命的异常情况。
        /// </summary>
        Warn = 3,

        /// <summary>
        /// 错误级别日志，表示程序运行时出现的异常或严重问题。
        /// </summary>
        Error = 4,

        /// <summary>
        /// 关闭所有日志输出。
        /// </summary>
        Off = 5
    }
}
