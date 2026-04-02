using System;
using System.Threading.Tasks;
using Quartz;
using IchiaNetworkMonitor.Common;
using IchiaNetworkMonitor.BLL;

namespace IchiaNetworkMonitor.Jobs
{
    [DisallowConcurrentExecution]
    public class TimeServiceRegistryJob : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            LogHelper.Info("[RegistryRepairJob] 正在执行定时注册表修復和時間同步...");

            if (RegistryHelper.CheckNtpSettings(ConfigHelper.Config.NtpServer, ConfigHelper.Config.SpecialPollInterval))
            {
                LogHelper.Info("[RegistryRepairJob] NTP 註冊表已正確配置，無需重複設定。");
                TimeServiceStatusManager.IsConfigured = true;
                return Task.CompletedTask;
            }
            
            // Apply registry settings (in case they were changed back by system/user)
            bool ntpOk = RegistryHelper.SetNtpSettings(ConfigHelper.Config.NtpServer, ConfigHelper.Config.SpecialPollInterval);
            TimeServiceStatusManager.IsConfigured = ntpOk;

            if (!ntpOk)
            {
                LogHelper.Warn("[RegistryRepairJob] 定時設置註冊表失敗，可能缺少權限。");
            }

            // Restart service and resync
            RegistryHelper.RestartTimeService();

            return Task.CompletedTask;
        }
    }
}
