namespace ProxyClient
{
    /// <summary>
    /// 连接重试的退避等待机制，支持异步等待，避免阻塞线程。
    /// </summary>
    class RetryBackoff
    {
        // 当前等待时间，单位毫秒，初始为1秒
        private int _millis = 1000;

        /// <summary>
        /// 异步等待当前退避时间后，延长等待时间（指数退避，最大60秒）。
        /// 使用异步等待避免阻塞调用线程，防止线程池线程被耗尽。
        /// </summary>
        public async Task WaitAndBackoffAsync()
        {
            int wait = _millis;

            // 输出等待日志
            Log.Warn($"服务器连接失败，等待下次重试 {wait} ms...");

            // 异步等待指定时间，不阻塞线程
            await Task.Delay(wait);

            // 退避时间指数增长，最大不超过60000ms（60秒）
            _millis = Math.Min(_millis * 2, 60000);
        }

        /// <summary>
        /// 重置等待时间，连接成功时调用，恢复初始等待时间。
        /// </summary>
        public void Reset()
        {
            _millis = 1000;
        }
    }
}
