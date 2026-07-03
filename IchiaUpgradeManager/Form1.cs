using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestSharp;
using IchiaUpgradeManager.Common;
using System.Net.Http;

namespace IchiaUpgradeManager
{
    public partial class Form1 : Form
    {
        private readonly string _downloadUrl;
        private readonly string _appDir;
        private readonly string _mainExeName = "IchiaNetworkMonitor.exe";
        private readonly string _mainProcessName = "IchiaNetworkMonitor";

        public Form1(string downloadUrl)
        {
            InitializeComponent();
            this.TopMost = true; // 設置為最頂層窗口
            _downloadUrl = downloadUrl;
            _appDir = AppDomain.CurrentDomain.BaseDirectory;

            this.Shown += Form1_Shown;
        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            try
            {
                LogHelper.Info("--- 開始升級任務 ---");
                await StartUpgrade();
                LogHelper.Info("--- 升級任務成功完成 ---");
            }
            catch (Exception ex)
            {
                LogHelper.Info($"升級錯誤: {ex.Message}");
                LogHelper.Info($"堆疊跟蹤: {ex.StackTrace}");
                MessageBox.Show($"升級過程中發生錯誤 / Error during upgrade: {ex.Message}\n\n更新已中止，程式即將關閉。\nUpdate aborted, the program will now close.", "升級失敗 / Upgrade Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // 用戶要求：如果失敗了，就關閉程式
            }
            finally
            {
                Application.Exit();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 點擊右上角 X 或 Alt+F4 時，CloseReason 為 UserClosing
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // 禁止手動關閉，確保升級任務能夠持續進行
            }
            base.OnFormClosing(e);
        }

        private async Task StartUpgrade()
        {
            LogHelper.Info($"下載鏈接: {_downloadUrl}");
            LogHelper.Info($"工作目錄: {_appDir}");

            // 1. 確保主程式已關閉 (使用 await 確保非阻塞等待)
            UpdateStatus("正在關閉主程式... / Closing main program...", 10);
            LogHelper.Info("正在檢查並等待主程式關閉...");

            // 注意：必須 await 異步方法，否則 UI 會在等待時卡住或邏輯跳掉
            if (!await EnsureProcessClosedAsync(_mainProcessName, 10))
            {
                LogHelper.Info("無法自動關閉主程式，提示用戶。");
                var result = MessageBox.Show("無法自動關閉 IchiaNetworkMonitor。請先手動關閉程式後，再點擊「重試」繼續更新。\nCannot close IchiaNetworkMonitor automatically. Please close it manually, then click Retry to continue.", "等待程序退出 / Waiting for Exit", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information);

                if (result == DialogResult.Cancel || !await EnsureProcessClosedAsync(_mainProcessName, 5))
                {
                    LogHelper.Info("用戶取消或主程式仍未關閉，終止升級。");
                    throw new Exception("主程式仍在運行中，升級無法繼續。");
                }
            }
            LogHelper.Info("主程式已確認關閉。");
            await Task.Delay(1000); // 這裡使用 Task.Delay 是正確的，它不會阻塞 UI

            // 2. 下載更新包
            UpdateStatus("正在從伺服器下載更新... / Downloading update from server...", 20);
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string tempDir = Path.Combine(_appDir, "Temp", timestamp);
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

            string tempZipPath = Path.Combine(tempDir, "ichia_update.zip");
            LogHelper.Info($"準備下載至臨時文件: {tempZipPath}");

            // DownloadFileAsync 內部應該已經處理了異步 IO
            await DownloadFileAsync(_downloadUrl, tempZipPath);
            LogHelper.Info("下載完成。");
            await Task.Delay(500);

            // 3. 解壓更新包 (使用 Task.Run 徹底將同步的解壓邏輯移到後台)
            UpdateStatus("正在套用更新文件... / Applying update files...", 70);
            LogHelper.Info("開始解壓並覆蓋文件...");

            // 將消耗 CPU 和大量磁碟 IO 的 UpdateFiles 封裝在 Task.Run 中
            await Task.Run(() => UpdateFiles(tempZipPath, _appDir));

            LogHelper.Info("文件更新完畢。");
            UpdateStatus("套用完成... / Applied...", 90);

            // 4. 清理並啟動
            try
            {
                if (Directory.Exists(tempDir))
                {
                    // 刪除文件也是 IO 操作，若文件很多，建議也放進 Task.Run
                    await Task.Run(() => Directory.Delete(tempDir, true));
                    LogHelper.Info("臨時目錄已清理。");
                }
            }
            catch (Exception ex) { LogHelper.Info($"清理臨時目錄失敗: {ex.Message}"); }

            UpdateStatus("升級完成，正在重啟主程式... / Upgrade complete, restarting...", 100);
            LogHelper.Info("準備重啟主程式...");
            await Task.Delay(1000);

            RestartMainApp();
            LogHelper.Info("主程式啟動指令已發送。");
        }
        private async Task DownloadFileAsync(string url, string targetPath)
        {
            using (var client = new HttpClient())
            {
                // 使用 GetAsync 並設置 HttpCompletionOption.ResponseHeadersRead 以儘早讀取響應頭
                using (var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();
                    long? totalBytes = response.Content.Headers.ContentLength;

                    // 開始下載流
                    using (var writer = File.OpenWrite(targetPath))
                    {
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        {
                            if (stream == null) throw new Exception("無法開啟下載流。");

                            byte[] buffer = new byte[8192];
                            long totalRead = 0;
                            int read;
                            while ((read = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                            {
                                await writer.WriteAsync(buffer, 0, read);
                                totalRead += read;

                                if (totalBytes.HasValue && totalBytes.Value > 0)
                                {
                                    int progress = (int)((double)totalRead / totalBytes.Value * 50) + 20; // 20%-70% 為下載進度
                                    UpdateStatus($"正在下載 / Downloading... {progress - 20}%", progress);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void UpdateStatus(string status, int progress)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateStatus(status, progress)));
                return;
            }
            lblStatus.Text = status;
            progressBar1.Value = Math.Min(100, progress);
        }

        private async Task<bool> EnsureProcessClosedAsync(string processName, int maxRetries)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                var processes = Process.GetProcessesByName(processName);
                if (processes.Length == 0) return true;

                foreach (var p in processes)
                {
                    try
                    {
                        if (!p.HasExited)
                        {
                            if (i < 3) p.CloseMainWindow();
                            else p.Kill();
                        }
                    }
                    catch { /* 忽略拒絕訪問等異常 */ }
                }
                // 使用 Task.Delay 而不是 Thread.Sleep
                // 這會異步等待，不會阻塞 UI 線程
                await Task.Delay(800);
            }
            return Process.GetProcessesByName(processName).Length == 0;
        }
        private void UpdateFiles(string zipPath, string targetDir)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name)) continue;

                    // 如果是升級程式自己，則將其解壓到特定的 Update 文件夾中。
                    // 這樣它就不會因為正在運行而被鎖定，主程式在下次啟動時可以完成更換。
                    if (entry.Name.Equals("IchiaUpgradeManager.exe", StringComparison.OrdinalIgnoreCase))
                    {
                        string upgradeUpdatePath = Path.Combine(targetDir, "Update", entry.Name);
                        string upgradeUpdateDir = Path.GetDirectoryName(upgradeUpdatePath);
                        if (!Directory.Exists(upgradeUpdateDir)) Directory.CreateDirectory(upgradeUpdateDir);
                        
                        LogHelper.Info($"將新版升級程式解壓到臨時目錄: {upgradeUpdatePath}");
                        try
                        {
                            entry.ExtractToFile(upgradeUpdatePath, true);
                        }
                        catch (Exception ex)
                        {
                            LogHelper.Warn($"解壓新版升級程式失敗 (可能是目錄已被佔用): {ex.Message}");
                        }
                        continue;
                    }

                    string destinationPath = Path.Combine(targetDir, entry.FullName);
                    string directoryPath = Path.GetDirectoryName(destinationPath);
                    if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);

                    try
                    {
                        entry.ExtractToFile(destinationPath, true);
                    }
                    catch (IOException ex)
                    {
                        throw new Exception($"無法更新文件 {entry.FullName}。{ex.Message}");
                    }
                }
            }
        }

        private void RestartMainApp()
        {
            string appPath = Path.Combine(_appDir, _mainExeName);
            if (File.Exists(appPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = appPath,
                    WorkingDirectory = _appDir,
                    UseShellExecute = true
                });
            }
        }
    }
}
