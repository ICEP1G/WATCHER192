using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DeviceItems
{
    /// <summary>
    /// A representation of a storage pool which can link multiple hard drives to one or multiple volumes and managed by a single storage controller (MSFT_StoragePool is the class used by the Storage Management and WMI classes on Windows)
    /// </summary>
    public class StoragePool
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public float Size { get; set; }
        public float? RemainingSpace { get; set; }
        public string RAIDHealthStatus { get; set; }
        public RAIDController RAIDController { get; set; }
        public List<HardDrive> HardDrives { get; set; }
        public List<Volume> Volumes { get; set; }
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfiguration { get; set; } = new();
    }
}
