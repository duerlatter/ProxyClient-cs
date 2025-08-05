using System;
using System.Linq;
using System.Net.NetworkInformation;

namespace ProxyClient
{
    /// <summary>
    /// 提供当前计算机唯一标识（机器码）的生成器。
    /// 默认基于首个有效物理网卡的 MAC 地址（可读格式）。
    /// </summary>
    public static class MachineCodeProvider
    {
        private static readonly string _machineCode = GenerateReadableMachineCode();

        /// <summary>
        /// 获取当前机器的唯一标识字符串，例如：CL-00E04C680001
        /// </summary>
        public static string GetMachineCode() => _machineCode;

        /// <summary>
        /// 生成一个具有可读性的机器码（来源：首个有效 MAC 地址）
        /// </summary>
        private static string GenerateReadableMachineCode()
        {
            try
            {
                var mac = NetworkInterface
                    .GetAllNetworkInterfaces()
                    .Where(nic =>
                        nic.OperationalStatus == OperationalStatus.Up &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        !nic.Description.ToLower().Contains("virtual") &&
                        !nic.Description.ToLower().Contains("pseudo"))
                    .Select(nic => nic.GetPhysicalAddress().ToString())
                    .FirstOrDefault(addr => !string.IsNullOrWhiteSpace(addr));

                if (!string.IsNullOrWhiteSpace(mac))
                {
                    return "ZC-" + mac.ToUpper();  // 加上前缀更清晰
                }

                return "ZC-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(); // fallback
            }
            catch
            {
                return "ZC-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(); // fallback
            }
        }
    }
}
