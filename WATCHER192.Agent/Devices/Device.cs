using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    public abstract class Device
    {
        public Device()
        {
        }

        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }
        public abstract DeviceConfiguration DeviceConfiguration { get; set; }

    }
}
