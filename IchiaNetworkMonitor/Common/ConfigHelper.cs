using System;
using System.IO;
using System.Web.Script.Serialization;
using IchiaNetworkMonitor.Model;

namespace IchiaNetworkMonitor.Common
{
    public static class ConfigHelper
    {
        private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        public static ConfigModel Config { get; private set; }

        /// <summary>
        /// 配置文件完整路径 / Full path of config.json
        /// </summary>
        public static string ConfigFilePath => ConfigPath;

        static ConfigHelper()
        {
            Load();
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    Config = serializer.Deserialize<ConfigModel>(json) ?? new ConfigModel();
                }
                else
                {
                    Config = new ConfigModel();
                    Save();
                }
            }
            catch (Exception)
            {
                Config = new ConfigModel();
            }
        }

        public static void Save()
        {
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(Config);
                File.WriteAllText(ConfigPath, json);
            }
            catch (Exception)
            {
                // Log or handle error
            }
        }
    }
}
