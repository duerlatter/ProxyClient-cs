using System.Net;

namespace ProxyClient
{
    public static class EndPointHelper
    {
        /// <summary>
        /// 根据字符串自动生成 IPEndPoint 或 DnsEndPoint。
        /// </summary>
        /// <param name="host">IP 地址或域名</param>
        /// <param name="port">端口号</param>
        /// <returns>IPEndPoint 或 DnsEndPoint</returns>
        public static EndPoint CreateEndPoint(string host, int port)
        {

            if (IPAddress.TryParse(host, out var ipAddress))
            {
                return new IPEndPoint(ipAddress, port);
            }
            else
            {
                return new DnsEndPoint(host, port);
            }
        }
    }
}
