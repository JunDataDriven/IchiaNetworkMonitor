using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace IchiaUpgradeManager
{
    internal static class Program
    {
        private static Mutex _mutex;

        /// <summary>
        /// 应用程序的主入口點。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // 1. 單實例檢查
            _mutex = new Mutex(true, "IchiaUpgradeManager_SingleInstance_Mutex", out bool isNewInstance);
            if (!isNewInstance)
            {
                MessageBox.Show("升級程序已在運行中。\nThe upgrade program is already running.", "提示 / Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 2. 基礎參數檢查
                if (args.Length == 0)
                {
                    MessageBox.Show("缺少下載 URL 參數。請從主程式啟動升級程序。\nMissing download URL argument. Please launch the upgrade program from the main application.", "Ichia 升級管理器 / Upgrade Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. 確保具備管理員權限
                if (!IsAdministrator())
                {
                    try
                    {
                        RestartAsAdministrator(args);
                        return;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"無法啟動管理員權限，請嘗試手動以「管理員身分」執行此程式。\nCannot elevate to administrator. Please try running this program manually as Administrator.\n錯誤 / Error: {ex.Message}", "權限請求失敗 / Elevation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 4. 啟動 UI 界面並開始更新
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1(args[0]));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"程式啟動時發生錯誤 / Error while starting: {ex.Message}", "錯誤 / Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 確保釋放 Mutex
                if (_mutex != null)
                {
                    if (isNewInstance)
                    {
                        try { _mutex.ReleaseMutex(); } catch { }
                    }
                    _mutex.Dispose();
                }
                
                // 最後確保關閉程序
                Application.Exit();
            }
        }

        private static bool IsAdministrator()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static void RestartAsAdministrator(string[] args)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                Arguments = string.Join(" ", args.Select(a => $"\"{a}\"")),
                Verb = "runas",
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }
    }
}
