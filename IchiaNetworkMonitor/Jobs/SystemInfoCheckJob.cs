using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Quartz;
using IchiaNetworkMonitor.BLL;
using IchiaNetworkMonitor.Common;

namespace IchiaNetworkMonitor.Jobs
{
    [DisallowConcurrentExecution]
    public class SystemInfoCheckJob : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var data = new SystemInfoData();
                data.MachineName = Environment.MachineName;
                data.TargetNtpServer = ConfigHelper.Config.NtpServer;

                var host = Dns.GetHostEntry(Dns.GetHostName());
                var ip = host.AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                data.IpAddress = ip?.ToString() ?? "未知";

                SystemInfoManager.CurrentInfo = data;
            }
            catch (Exception ex)
            {
                LogHelper.Error("[SystemInfoCheckJob] 更新系统信息失败", ex);
            }

            return Task.CompletedTask;
        }
    }
}
