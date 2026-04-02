using System;
using System.Diagnostics;
using Microsoft.Win32;

namespace IchiaNetworkMonitor.Common
{
    public static class RegistryHelper
    {
        public static bool SetNtpSettings(string ntpServer, int specialPollInterval)
        {
            try
            {
                LogHelper.Info($"设置 NTP: Server={ntpServer}, Interval={specialPollInterval}");
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\Parameters", true))
                {
                    key.SetValue("NtpServer", ntpServer + ",0x9", RegistryValueKind.String);
                }

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\TimeProviders\NtpClient", true))
                {
                    key.SetValue("SpecialPollInterval", specialPollInterval, RegistryValueKind.DWord);
                }

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\Config", true))
                {
                    key.SetValue("AnnounceFlags", 5, RegistryValueKind.DWord);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error("设置 NTP 註冊表失敗", ex);
                return false;
            }
        }
        public static bool CheckNtpSettings(string ntpServer, int specialPollInterval)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\Parameters", false))
                {
                    if (key == null || (key.GetValue("NtpServer") as string) != ntpServer + ",0x9") return false;
                }

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\TimeProviders\NtpClient", false))
                {
                    if (key == null || Convert.ToInt32(key.GetValue("SpecialPollInterval")) != specialPollInterval) return false;
                }

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\Config", false))
                {
                    if (key == null || Convert.ToInt32(key.GetValue("AnnounceFlags")) != 5) return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error("檢查 NTP 註冊表失敗", ex);
                return false;
            }
        }

        public static void RestartTimeService()
        {
            try
            {
                LogHelper.Info("正在重启时间服务...");
                Process stopProcess = Process.Start(new ProcessStartInfo("net", "stop w32time") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden });
                stopProcess.WaitForExit();

                Process startProcess = Process.Start(new ProcessStartInfo("net", "start w32time") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden });
                startProcess.WaitForExit();

                Process resyncProcess = Process.Start(new ProcessStartInfo("w32tm", "/resync") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden });
                resyncProcess.WaitForExit();
            }
            catch (Exception)
            {
                // handle error
            }
        }
    }
}
