using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Quartz;
using IchiaNetworkMonitor.BLL;
using IchiaNetworkMonitor.Common;
using IchiaNetworkMonitor.Model;

namespace IchiaNetworkMonitor.Jobs
{
    [DisallowConcurrentExecution]
    public class NetworkCheckJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            var targetIp = ConfigHelper.Config.NtpServer;
            var pingCount = ConfigHelper.Config.PingCount;

            var pingTasks = new List<Task<PingReply>>();
            for (int i = 0; i < pingCount; i++)
            {
                pingTasks.Add(SendSinglePingAsync(targetIp, 3000));
            }

            PingReply[] results = await Task.WhenAll(pingTasks);
            int successCount = results.Count(r => r != null && r.Status == IPStatus.Success);

            NetworkStatus newStatus = successCount > 0 ? NetworkStatus.Normal : NetworkStatus.Abnormal;
            LogHelper.Info($"[NetworkCheckJob] 网络检查完成: {successCount}/{pingCount} 成功, 狀態: {newStatus}");

            NetworkStatusManager.CurrentStatus = newStatus;
        }

        private async Task<PingReply> SendSinglePingAsync(string ip, int timeout)
        {
            using (var p = new Ping())
            {
                try
                {
                    return await p.SendPingAsync(ip, timeout);
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}
