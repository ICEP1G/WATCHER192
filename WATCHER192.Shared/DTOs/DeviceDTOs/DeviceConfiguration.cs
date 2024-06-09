using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class DeviceConfiguration
    {
        public DeviceConfiguration() { }

        public List<HardDrive> HardDrives { get; set; }
        public List<DiskPartition> DiskPartitions { get; set; }
        public List<Volume> Volumes { get; set; }
        public List<OSLogConfiguration> LogConfiguration { get; set; }

    }
}
