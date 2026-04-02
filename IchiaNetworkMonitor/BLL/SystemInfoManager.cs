using System;

namespace IchiaNetworkMonitor.BLL
{
    public static class SystemInfoManager
    {
        public static event Action<SystemInfoData> InfoChanged;

        private static SystemInfoData _currentInfo = new SystemInfoData();

        public static SystemInfoData CurrentInfo
        {
            get => _currentInfo;
            set
            {
                _currentInfo = value;
                InfoChanged?.Invoke(_currentInfo);
            }
        }
    }

    public class SystemInfoData
    {
        public string MachineName { get; set; } = "-";
        public string IpAddress { get; set; } = "-";
        public string TargetNtpServer { get; set; } = "-";
    }
}
