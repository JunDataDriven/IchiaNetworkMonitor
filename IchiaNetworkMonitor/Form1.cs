using IchiaNetworkMonitor.BLL;
using IchiaNetworkMonitor.Common;
using IchiaNetworkMonitor.Model;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IchiaNetworkMonitor
{
    public partial class Form1 : Form
    {
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _trayMenu;

        public Form1()
        {
            // 修复：确保 components 不为 null
            if (this.components == null)
                this.components = new System.ComponentModel.Container();

            InitializeComponent();
            this.TopMost = true; // 設置為最頂層窗口
            this.Icon = new Icon("img/app.ico"); // 这里指定图标文件的路径

            this.label_version.Text = $"版本 / Version：V{Application.ProductVersion}";
            InitializeTray();
            // Startup Quartz Jobs
            NetworkStatusManager.StatusChanged += UpdateNetworkStatusUI;
            TimeServiceStatusManager.StatusChanged += UpdateTimeServiceRegistryStatusUI;
            SystemInfoManager.InfoChanged += UpdateSystemInfoUI;
            Task.Run(async () => await SchedulerManager.Start());
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int RegisterWindowMessage(string msg);
        public static readonly int WM_SHOWME = RegisterWindowMessage("WM_SHOWME_ICHIA_NETWORK_MONITOR");

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SHOWME)
            {
                ShowMainForm();
            }
            base.WndProc(ref m);
        }

        private void ShowMainForm()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(ShowMainForm));
                return;
            }

            LogHelper.Info("[UI] 正在強制顯示主介面...");

            this.ShowInTaskbar = true;
            this.Visible = true;
            
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            
            this.Show();
            this.Activate();
            this.BringToFront();
            this.TopMost = true;
        }



        private void InitializeTray()
        {


            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("显示主界面 / Show", null, (s, e) => { this.ShowInTaskbar = true; this.Show(); this.WindowState = FormWindowState.Normal; });
            _trayMenu.Items.Add(new ToolStripSeparator());

            _notifyIcon = new NotifyIcon(this.components)
            {
                Icon = CreateColorIcon(NetworkStatus.Unknown),
                Visible = true,
                Text = "Ichia 网络状态监控 / Network Monitor - 检查中... / Checking...",
                ContextMenuStrip = _trayMenu
            };



            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private Icon CreateColorIcon(NetworkStatus status)
        {


            if (status == NetworkStatus.Normal)
            {
                // 1. 先將 BMP 載入為 Bitmap
                using (Bitmap bitmap = new Bitmap("img/green2.bmp"))
                {
                    // 2. 獲取 Hicon (Windows 圖標句柄)
                    IntPtr hIcon = bitmap.GetHicon();

                    // 3. 從句柄建立 Icon 物件
                    Icon icon = Icon.FromHandle(hIcon);

                    // 注意：Icon.FromHandle 建立的是託管對象，但底層的 Hicon 仍需手動釋放
                    // 為了避免內存洩漏，通常會在表單關閉時處理，或複製一份副本
                    return (Icon)icon.Clone();

                    // 提示：在實際頻繁切換的場景中，建議將生成的 Icon 快取起來重複使用，
                    // 而不是每次都從磁碟讀取並轉換。
                }
            }
            else if (status == NetworkStatus.Abnormal)
            {

                // 1. 先將 BMP 載入為 Bitmap
                using (Bitmap bitmap = new Bitmap("img/red2.bmp"))
                {
                    // 2. 獲取 Hicon (Windows 圖標句柄)
                    IntPtr hIcon = bitmap.GetHicon();

                    // 3. 從句柄建立 Icon 物件
                    Icon icon = Icon.FromHandle(hIcon);

                    // 注意：Icon.FromHandle 建立的是託管對象，但底層的 Hicon 仍需手動釋放
                    // 為了避免內存洩漏，通常會在表單關閉時處理，或複製一份副本
                    return (Icon)icon.Clone();

                    // 提示：在實際頻繁切換的場景中，建議將生成的 Icon 快取起來重複使用，
                    // 而不是每次都從磁碟讀取並轉換。
                }

            }
            else
            {
                return SystemIcons.Application; // 使用默认应用程序图标作为灰色状态的占位符
            }

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.WindowState = FormWindowState.Minimized;
                this.Hide();
                LogHelper.Info("用戶點擊關閉，程式已隱藏至托盤。");
            }
            base.OnFormClosing(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Hide();
        }


        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var form = new ConfigForm())
            {
                form.ShowDialog(this);
            }
        }


        #region  狀態更新


        private void UpdateSystemInfoUI(SystemInfoData data)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateSystemInfoUI(data)));
                return;
            }
            this.label_name_value.Text = data.MachineName;
            this.label_ip_value.Text = data.IpAddress;
            this.label_time_value.Text = data.TargetNtpServer;
        }

        private void UpdateNetworkStatusUI(NetworkStatus status)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateNetworkStatusUI(status)));
                return;
            }

            switch (status)
            {
                case NetworkStatus.Normal:
                    _notifyIcon.Icon = CreateColorIcon(status);
                    _notifyIcon.Text = "网络正常 / Network Normal";
                    this.label_status.Text = "网络状态：正常 / Network: Normal";
                    this.label_status.ForeColor = Color.Green;

                    // 確保表單未被銷毀
                    if (this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.Invoke(new Action(() =>
                        {
                            this.WindowState = FormWindowState.Minimized;
                            this.Hide();
                            LogHelper.Info("[UI] 网络正常，自動隱藏主介面。");
                        }));
                    }

                    break;
                case NetworkStatus.Abnormal:
                    _notifyIcon.Icon = CreateColorIcon(status);
                    _notifyIcon.Text = "网络异常 / Network Abnormal";
                    this.label_status.Text = "网络状态：异常 / Network: Abnormal";
                    this.label_status.ForeColor = Color.Red;
                    LogHelper.Warn("[UI] 檢測到網路異常，準備彈出介面。");
                    ShowMainForm();
                    break;
                default:
                    _notifyIcon.Icon = CreateColorIcon(status);
                    _notifyIcon.Text = "检查中... / Checking...";
                    this.label_status.Text = "网络状态：检查中... / Network: Checking...";
                    this.label_status.ForeColor = Color.Gray;
                    break;
            }
        }

        private void UpdateTimeServiceRegistryStatusUI(bool success)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateTimeServiceRegistryStatusUI(success)));
                return;
            }
            UpdateTimeServiceRegistryStatus(success);
        }


        private void UpdateTimeServiceRegistryStatus(bool success)
        {
            if (success)
            {
                this.label_ntp_value.Text = "配置成功 / Configured";
                this.label_ntp_value.ForeColor = Color.Green;
            }
            else
            {
                this.label_ntp_value.Text = "配置失败 (需管理员权限) / Failed (Admin required)";
                this.label_ntp_value.ForeColor = Color.Red;
                ShowMainForm();
            }
        }


        #endregion

    }


}
