using System.Windows.Forms;

namespace IchiaNetworkMonitor
{
    partial class Form1
    {
        /// <summary>
        ///  
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///     
        /// </summary>
        /// <param name="disposing"> </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 

        /// <summary>
        ///  
        ///  
        /// </summary>
        private void InitializeComponent()
        {
            this.label_status = new System.Windows.Forms.Label();
            this.panel_info = new System.Windows.Forms.TableLayoutPanel();
            this.label_ip_title = new System.Windows.Forms.Label();
            this.label_ip_value = new System.Windows.Forms.Label();
            this.label_name_title = new System.Windows.Forms.Label();
            this.label_name_value = new System.Windows.Forms.Label();
            this.label_ntp_title = new System.Windows.Forms.Label();
            this.label_ntp_value = new System.Windows.Forms.Label();
            this.label_time_title = new System.Windows.Forms.Label();
            this.label_time_value = new System.Windows.Forms.Label();
            this.label_version = new System.Windows.Forms.Label();
            this.panel_info.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_status
            // 
            this.label_status.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_status.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_status.Location = new System.Drawing.Point(10, 10);
            this.label_status.Name = "label_status";
            this.label_status.Size = new System.Drawing.Size(464, 38);
            this.label_status.TabIndex = 0;
            this.label_status.Text = "Ichia 网络状态監控工具";
            this.label_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_info
            // 
            this.panel_info.ColumnCount = 2;
            this.panel_info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.panel_info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.panel_info.Controls.Add(this.label_ip_title, 0, 0);
            this.panel_info.Controls.Add(this.label_ip_value, 1, 0);
            this.panel_info.Controls.Add(this.label_name_title, 0, 1);
            this.panel_info.Controls.Add(this.label_name_value, 1, 1);
            this.panel_info.Controls.Add(this.label_ntp_title, 0, 2);
            this.panel_info.Controls.Add(this.label_ntp_value, 1, 2);
            this.panel_info.Controls.Add(this.label_time_title, 0, 3);
            this.panel_info.Controls.Add(this.label_time_value, 1, 3);
            this.panel_info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_info.Location = new System.Drawing.Point(10, 48);
            this.panel_info.Name = "panel_info";
            this.panel_info.RowCount = 4;
            this.panel_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panel_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panel_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panel_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panel_info.Size = new System.Drawing.Size(464, 193);
            this.panel_info.TabIndex = 1;
            // 
            // label_ip_title
            // 
            this.label_ip_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_ip_title.Location = new System.Drawing.Point(3, 0);
            this.label_ip_title.Name = "label_ip_title";
            this.label_ip_title.Size = new System.Drawing.Size(179, 48);
            this.label_ip_title.TabIndex = 0;
            this.label_ip_title.Text = "本机 IP 地址：";
            this.label_ip_title.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_ip_value
            // 
            this.label_ip_value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_ip_value.Location = new System.Drawing.Point(188, 0);
            this.label_ip_value.Name = "label_ip_value";
            this.label_ip_value.Size = new System.Drawing.Size(273, 48);
            this.label_ip_value.TabIndex = 1;
            this.label_ip_value.Text = "-";
            this.label_ip_value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_name_title
            // 
            this.label_name_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_name_title.Location = new System.Drawing.Point(3, 48);
            this.label_name_title.Name = "label_name_title";
            this.label_name_title.Size = new System.Drawing.Size(179, 48);
            this.label_name_title.TabIndex = 2;
            this.label_name_title.Text = "本机名称：";
            this.label_name_title.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_name_value
            // 
            this.label_name_value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_name_value.Location = new System.Drawing.Point(188, 48);
            this.label_name_value.Name = "label_name_value";
            this.label_name_value.Size = new System.Drawing.Size(273, 48);
            this.label_name_value.TabIndex = 3;
            this.label_name_value.Text = "-";
            this.label_name_value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_ntp_title
            // 
            this.label_ntp_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_ntp_title.Location = new System.Drawing.Point(3, 96);
            this.label_ntp_title.Name = "label_ntp_title";
            this.label_ntp_title.Size = new System.Drawing.Size(179, 48);
            this.label_ntp_title.TabIndex = 4;
            this.label_ntp_title.Text = "时间服务器配置：";
            this.label_ntp_title.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_ntp_value
            // 
            this.label_ntp_value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_ntp_value.Location = new System.Drawing.Point(188, 96);
            this.label_ntp_value.Name = "label_ntp_value";
            this.label_ntp_value.Size = new System.Drawing.Size(273, 48);
            this.label_ntp_value.TabIndex = 5;
            this.label_ntp_value.Text = "检查中...";
            this.label_ntp_value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_time_title
            // 
            this.label_time_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_time_title.Location = new System.Drawing.Point(3, 144);
            this.label_time_title.Name = "label_time_title";
            this.label_time_title.Size = new System.Drawing.Size(179, 49);
            this.label_time_title.TabIndex = 6;
            this.label_time_title.Text = "同步伺服器：";
            this.label_time_title.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_time_value
            // 
            this.label_time_value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_time_value.Location = new System.Drawing.Point(188, 144);
            this.label_time_value.Name = "label_time_value";
            this.label_time_value.Size = new System.Drawing.Size(273, 49);
            this.label_time_value.TabIndex = 7;
            this.label_time_value.Text = "-";
            this.label_time_value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_version
            // 
            this.label_version.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label_version.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_version.ForeColor = System.Drawing.Color.Gray;
            this.label_version.Location = new System.Drawing.Point(10, 241);
            this.label_version.Name = "label_version";
            this.label_version.Size = new System.Drawing.Size(464, 30);
            this.label_version.TabIndex = 2;
            this.label_version.Text = "版本：V1.0.0.0";
            this.label_version.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 281);
            this.Controls.Add(this.panel_info);
            this.Controls.Add(this.label_status);
            this.Controls.Add(this.label_version);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(500, 320);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(500, 320);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ichia 网络状态監控工具";
            this.panel_info.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label label_status;
        private System.Windows.Forms.TableLayoutPanel panel_info;
        private Label label_ip_title;
        private Label label_ip_value;
        private Label label_name_title;
        private Label label_name_value;
        private Label label_ntp_title;
        private Label label_ntp_value;
        private Label label_time_title;
        private Label label_time_value;
        private Label label_version;

        #endregion
    }
}
