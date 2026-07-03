using System;
using System.Threading.Tasks;
using Quartz;
using Quartz.Impl;
using IchiaNetworkMonitor.Jobs;
using IchiaNetworkMonitor.Common;

namespace IchiaNetworkMonitor.BLL
{
    public static class SchedulerManager
    {
        private static IScheduler _scheduler;

        public static async Task Start()
        {
            try
            {
                // Grab the Scheduler instance from the Factory
                StdSchedulerFactory factory = new StdSchedulerFactory();
                _scheduler = await factory.GetScheduler();

                await _scheduler.Start();

                // Define Network Check Job
                IJobDetail networkJob = JobBuilder.Create<NetworkCheckJob>()
                    .WithIdentity("networkCheckJob", "group1")
                    .Build();

                ITrigger networkTrigger = TriggerBuilder.Create()
                    .WithIdentity("networkCheckTrigger", "group1")
                    .StartNow()
                    .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(ConfigHelper.Config.PingCheckInterval)
                        .RepeatForever())
                    .Build();

                await _scheduler.ScheduleJob(networkJob, networkTrigger);

                // Define Registry Repair Job
                IJobDetail registryJob = JobBuilder.Create<TimeServiceRegistryJob>()
                    .WithIdentity("registryRepairJob", "group1")
                    .Build();

                ITrigger registryTrigger = TriggerBuilder.Create()
                    .WithIdentity("registryRepairTrigger", "group1")
                    .StartNow()
                    .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(ConfigHelper.Config.SpecialPollInterval)
                        .RepeatForever())
                    .Build();

                await _scheduler.ScheduleJob(registryJob, registryTrigger);

                // Define System Info Job
                IJobDetail systemInfoJob = JobBuilder.Create<SystemInfoCheckJob>()
                    .WithIdentity("systemInfoJob", "group1")
                    .Build();

                ITrigger systemInfoTrigger = TriggerBuilder.Create()
                    .WithIdentity("systemInfoTrigger", "group1")
                    .StartNow()
                    .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(ConfigHelper.Config.SystemInfoCheckInterval)
                        .RepeatForever())
                    .Build();

                await _scheduler.ScheduleJob(systemInfoJob, systemInfoTrigger);

                // Define Check Version Job
                IJobDetail checkVersionJob = JobBuilder.Create<CheckVersionJob>()
                    .WithIdentity("checkVersionJob", "group1")
                    .Build();

                ITrigger checkVersionTrigger = TriggerBuilder.Create()
                    .WithIdentity("checkVersionTrigger", "group1")
                    .StartNow()
                    .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(ConfigHelper.Config.VersionCheckInterval)
                        .RepeatForever())
                    .Build();

                await _scheduler.ScheduleJob(checkVersionJob, checkVersionTrigger);

                LogHelper.Info("Quartz.NET 调度中心已启动成功。");
            }
            catch (Exception ex)
            {
                LogHelper.Error("启动 Quartz.NET 调度中心失败", ex);
            }
        }

        /// <summary>
        /// 按当前配置重新排程所有任务，使间隔类设置无需重启即时生效。
        /// Reschedule all jobs with the current config so interval changes take effect without a restart.
        /// </summary>
        public static async Task ApplyConfigChanges()
        {
            if (_scheduler == null)
            {
                return;
            }

            try
            {
                await RescheduleTrigger("networkCheckTrigger", "group1", ConfigHelper.Config.PingCheckInterval);
                await RescheduleTrigger("registryRepairTrigger", "group1", ConfigHelper.Config.SpecialPollInterval);
                await RescheduleTrigger("systemInfoTrigger", "group1", ConfigHelper.Config.SystemInfoCheckInterval);
                await RescheduleTrigger("checkVersionTrigger", "group1", ConfigHelper.Config.VersionCheckInterval);
                LogHelper.Info("[Config] 已按新配置重新排程所有任务，设置即时生效。");
            }
            catch (Exception ex)
            {
                LogHelper.Error("按新配置重新排程任务失败", ex);
            }
        }

        private static async Task RescheduleTrigger(string name, string group, int intervalSeconds)
        {
            if (intervalSeconds <= 0)
            {
                return;
            }

            var triggerKey = new TriggerKey(name, group);
            ITrigger newTrigger = TriggerBuilder.Create()
                .WithIdentity(name, group)
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithIntervalInSeconds(intervalSeconds)
                    .RepeatForever())
                .Build();

            await _scheduler.RescheduleJob(triggerKey, newTrigger);
        }

        public static async Task Shutdown()
        {
            if (_scheduler != null)
            {
                await _scheduler.Shutdown();
            }
        }
    }
}
