using System;

namespace IchiaNetworkMonitor.Model
{
    public class ConfigModel
    {
        /// <summary>
        /// 时间同步服务器地址
        /// </summary>
        public string NtpServer { get; set; } = "192.168.120.249";

        /// <summary>
        /// 轮询间隔（秒）
        /// </summary>
        public int SpecialPollInterval { get; set; } = 3600;

        /// <summary>
        /// Ping 检查间隔（秒）
        /// </summary>
        public int PingCheckInterval { get; set; } = 10;

        /// <summary>
        /// 每次检查 Ping 的次数
        /// </summary>
        public int PingCount { get; set; } = 3;

        /// <summary>
        /// 系统信息更新间隔（秒）
        /// </summary>
        public int SystemInfoCheckInterval { get; set; } = 60;

        /// <summary>
        /// 版本檢查 URL
        /// </summary>
        public string VersionCheckUrl { get; set; } = "http://api.ichia.com/cis/public/api/VerMgr/CheckIcaNetworkMgrVer";

        /// <summary>
        /// 版本檢查間隔（秒）
        /// </summary>
        public int VersionCheckInterval { get; set; } = 60;
    }
}
