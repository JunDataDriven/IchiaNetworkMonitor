using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IchiaNetworkMonitor.Model
{
    public class IchiaNetworkMgrVerResponse
    {
        public string Version { get; set; }
        public string DownloadUrl { get; set; }


        public bool NeedUpdate { get; set; } = false;
    }
}
