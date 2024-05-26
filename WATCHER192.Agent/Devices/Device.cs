using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceSnapshots;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    public abstract class Device
    {
        public Device(string name, string deviceType)
        {
            Name = name;
            DeviceType = deviceType;
        }

        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }
        public abstract IDeviceConfiguration DeviceConfiguration { get; set; }
        public abstract IDeviceSnapshot DeviceSnapshot { get; set; }

    }
}
