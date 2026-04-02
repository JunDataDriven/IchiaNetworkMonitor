using IchiaNetworkMonitor.Common;
using IchiaNetworkMonitor.Model;
using Quartz;
using RestSharp;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

[DisallowConcurrentExecution]
public class CheckVersionJob : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        LogHelper.Info("[CheckVersionJob] 開始檢查版本...");

        try
        {
            string url = ConfigHelper.Config.VersionCheckUrl;
            if (string.IsNullOrEmpty(url))
            {
                LogHelper.Info("[CheckVersionJob] 未配置 VersionCheckUrl，跳過檢查。");
                return;
            }

            var client = new RestClient(url);
            var host = Dns.GetHostEntry(Dns.GetHostName());
            var ip = host.AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
            var postData = new IchiaNetworkMgrVerRequest
            {
                MachineName = Environment.MachineName,
                CurrentVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString(),
                MachineIp = ip?.ToString() ?? "未知"
            };
            var request = new RestRequest("", Method.Post)
            {
                RequestFormat = DataFormat.Json
            };
            request.AddHeader("Authorization", "0d472836-45fb-48fb-9300-ddd50869caa1");
            request.AddJsonBody(postData);

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                LogHelper.Error($"[CheckVersionJob] 獲取版本資訊失敗: {response.StatusCode}");
                return;
            }

            string json = response.Content;

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            var verResponse = serializer.Deserialize<IchiaNetworkMgrVerResponse>(json);

            if (verResponse != null && verResponse.NeedUpdate)
            {

                LogHelper.Info($"[CheckVersionJob] 發現新版本: {verResponse.Version}，當前版本: {postData.CurrentVersion}");

                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string upgradeManagerPath = Path.Combine(appDir, "IchiaUpgradeManager.exe");

                if (File.Exists(upgradeManagerPath))
                {
                    LogHelper.Info("[CheckVersionJob] 啟動 IchiaUpgradeManager 進行下載更新...");

                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = upgradeManagerPath,
                        Arguments = $"\"{verResponse.DownloadUrl}\"",
                        UseShellExecute = true,
                        Verb = "runas",
                        WindowStyle = ProcessWindowStyle.Normal
                    };

                    Process.Start(startInfo);
                }
                else
                {
                    LogHelper.Error($"[CheckVersionJob] 找不到 IchiaUpgradeManager.exe: {upgradeManagerPath}");
                }

            }

            else
            {
                LogHelper.Info("[CheckVersionJob] 目前已是最新版本。");
                // 如果升級程式還在運行，則將其關閉
                KillUpgradeProcess();
                // 檢查是否有待更新的升級程式
                UpdateUpgradeManagerIfPending();
            }
        }
        catch (Exception ex)
        {
            LogHelper.Error("[CheckVersionJob] 檢查版本時發生錯誤", ex);
        }
    }

    private void KillUpgradeProcess()
    {
        try
        {
            var processes = Process.GetProcessesByName("IchiaUpgradeManager");
            foreach (var p in processes)
            {
                try
                {
                    if (!p.HasExited)
                    {
                        p.Kill();
                        LogHelper.Info("[CheckVersionJob] 已強制關閉運行中的 IchiaUpgradeManager。");
                    }
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            LogHelper.Error("[CheckVersionJob] 嘗試關閉 IchiaUpgradeManager 時發生錯誤", ex);
        }
    }

    private void UpdateUpgradeManagerIfPending()
    {
        try
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string pendingUpgradePath = Path.Combine(appDir, "Update", "IchiaUpgradeManager.exe");
            string currentUpgradePath = Path.Combine(appDir, "IchiaUpgradeManager.exe");

            if (File.Exists(pendingUpgradePath))
            {
                LogHelper.Info("[CheckVersionJob] 發現待更新的 IchiaUpgradeManager.exe，正在覆蓋...");
                File.Copy(pendingUpgradePath, currentUpgradePath, true);
                File.Delete(pendingUpgradePath);
                
                // 嘗試刪除空文件夾
                string updateDir = Path.GetDirectoryName(pendingUpgradePath);
                if (Directory.Exists(updateDir) && Directory.GetFiles(updateDir).Length == 0)
                {
                    Directory.Delete(updateDir);
                }
                
                LogHelper.Info("[CheckVersionJob] IchiaUpgradeManager 更新完成。");
            }
        }
        catch (Exception ex)
        {
            LogHelper.Error("[CheckVersionJob] 更新 IchiaUpgradeManager 時發生錯誤", ex);
        }
    }

    
}