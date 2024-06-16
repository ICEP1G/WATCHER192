using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs
{
    /// <summary>
    /// A representation of a volume which can be simple or assigned to multiple partitions if RAID is used. (LogicalDisk and Volume are class used by the Storage Management and WMI classes on Windows)
    /// </summary>
    public class VolumeDTO
    {
        public string Name { get; set; }
        public char? Letter { get; set; }
        public float Size { get; set; }
        public float? RemainingSpace { get; set; }
        public string RAIDHealthStatus { get; set; }
        public string HealthStatus { get; set; }
        public bool IsOnline { get; set; } = true;
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }

        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();

    }
}
