using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.DeviceItems.Volumes.NAS_Volumes
{
    public abstract class NAS_Volume : Volume
    {
        public float RemainingSpace { get; set; }
    }
}
