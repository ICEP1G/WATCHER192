using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems.Volumes;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// Allow to see informations about storage strategy such as RAID configuration and their nested Hardrives and Volumes
    /// </summary>
    public class StorageController
    {
        public string Name { get; set; }
        public string DrivesStrategy { get; set; } // RAID 5, RAID 1...
        public string Status { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; }

        public List<HardDrive> hardDrives { get; set; }
        public List<Volume> Volumes { get; set; }

    }
}
