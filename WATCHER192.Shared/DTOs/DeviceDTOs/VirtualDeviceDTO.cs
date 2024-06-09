using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Logs;
using WATCHER192.Shared.DeviceItems.Updates;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class VirtualDeviceDTO
    {
        public VirtualDeviceDTO(string name, string deviceType, string operatingSystem, string distribution)
        {

            OperatingSystem = operatingSystem;
            Distribution = distribution;
        }


        public string Name { get; set; }
        public string DeviceType { get; set; }
        public string OperatingSystem { get; set; }
        public string Distribution { get; set; }

        public List<DiskPartition> DiskPartitions { get; set; } = new();
        public List<Volume> Volumes { get; set; } = new();
        public CPU CPU { get; set; }
        public RAM RAM { get; set; }
        public Network Network { get; set; }
        public List<OSUser> Users { get; set; } = new();
        public List<OSlog> Logs { get; set; } = new();
        public List<OSLogConfiguration> LogConfigurations { get; set; } = new();
        public List<OSUpdate> Updates { get; set; } = new();



    }
}
