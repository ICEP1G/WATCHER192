using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.DeviceItems.Volumes.NAS_Volumes
{
    public class NAS_QNAP_Volume : NAS_Volume
    {
        public string Status { get; set; }
        public int RaidLevel { get; set; }
    }
}
