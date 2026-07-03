using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IchiaNetworkMonitor.Common;

using System.Runtime.InteropServices;
using System.Security.Principal;

namespace IchiaNetworkMonitor
{
    internal static class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int RegisterWindowMessage(string msg);
        public static readonly int WM_SHOWME = RegisterWindowMessage("WM_SHOWME_ICHIA_NETWORK_MONITOR");

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);

        /// <summary>
        ///////// 应用程序的主入口点。
        /// </summary>
        static System.Threading.Mutex mutex = new System.Threading.Mutex(true, "IchiaNetworkMonitorUniqueMutex");

        [STAThread]
        static void Main()
        {
            // 將當前工作目錄設置為應用程式所在目錄，避免通過排程啟動時因缺少 WorkingDirectory 導致讀不到配置而崩潰 (0xE0434352)
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
            {
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.UseShellExecute = true;
                    startInfo.WorkingDirectory = Environment.CurrentDirectory;
                    startInfo.FileName = Application.ExecutablePath;
                    startInfo.Verb = "runas";
                    Process.Start(startInfo);
                }
                catch (Exception ex)
                {
                    LogHelper.Error("無法獲取系統管理員權限", ex);
                    MessageBox.Show("此應用程式需要系統管理員權限才能執行。\r\nThis application requires administrator privileges to run.", "權限不足 / Insufficient Privileges", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                try
                {
                    LogHelper.Info("应用程序正在启动...");
                
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Form1());
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
            else
            {
                LogHelper.Warn("偵測到應用程式已在執行中，嘗試喚醒現有執行個體。");
                PostMessage((IntPtr)0xffff, WM_SHOWME, IntPtr.Zero, IntPtr.Zero);
            }
        }

   
    }
}
