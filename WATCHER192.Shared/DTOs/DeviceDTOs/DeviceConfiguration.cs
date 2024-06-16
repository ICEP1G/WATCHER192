using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class DeviceConfiguration
    {
        public DeviceConfiguration() { }

        public List<HardDriveDTO> HardDrives { get; set; }
        public List<DiskPartitionDTO> DiskPartitions { get; set; }
        public List<VolumeDTO> Volumes { get; set; }
        public List<OSLogConfigurationDTO> LogConfiguration { get; set; }

    }
}
