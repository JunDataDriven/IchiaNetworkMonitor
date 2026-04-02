using System;
using IchiaNetworkMonitor.Model;

namespace IchiaNetworkMonitor.BLL
{
    public static class NetworkStatusManager
    {
        public static event Action<NetworkStatus> StatusChanged;
        private static NetworkStatus _currentStatus = NetworkStatus.Unknown;

        public static NetworkStatus CurrentStatus
        {
            get => _currentStatus;
            set
            {
                if (_currentStatus != value)
                {
                    _currentStatus = value;
                    StatusChanged?.Invoke(_currentStatus);
                }
            }
        }
    }
}
