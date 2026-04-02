using NLog;
using System;

namespace IchiaUpgradeManager.Common
{
    public static class LogHelper
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public static void Info(string message) => Logger.Info(message);
        public static void Error(string message, Exception ex = null)
        {
            if (ex != null) Logger.Error(ex, message);
            else Logger.Error(message);
        }
        public static void Warn(string message) => Logger.Warn(message);
    }
}
