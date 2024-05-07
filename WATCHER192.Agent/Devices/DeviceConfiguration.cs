using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;

namespace WATCHER192.Agent.Devices
{
    public class DeviceConfiguration
    {
        public DeviceConfiguration() { }

        public List<HardDrive> HardDrives { get; set; }
        public List<DiskPartition> DiskPartitions { get; set; }
        public List<Volume> Volumes { get; set; }
        public List<LogConfiguration> LogConfiguration { get; set; }

    }
}
