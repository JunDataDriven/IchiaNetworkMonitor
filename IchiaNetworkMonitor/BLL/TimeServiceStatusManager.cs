using System;

namespace IchiaNetworkMonitor.BLL
{
    public static class TimeServiceStatusManager
    {
        public static event Action<bool> StatusChanged;
        private static bool _isConfigured = false;

        public static bool IsConfigured
        {
            get => _isConfigured;
            set
            {
                if (_isConfigured != value)
                {
                    _isConfigured = value;
                    StatusChanged?.Invoke(_isConfigured);
                }
            }
        }
    }
}
