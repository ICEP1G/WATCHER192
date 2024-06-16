using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs
{
    /// <summary>
    /// A representation from an hard drive partition. (DiskPartition is the class used in the WMI)
    /// </summary>
    public class DiskPartitionDTO
    {
        public DiskPartitionDTO()
        {
        }


        public int HardDriveIndexNumber { get; set; }
        public int IndexNumber { get; set; }
        public float Size { get; set; }
        public string OperationalStatus { get; set; }
        public bool? Bootable { get; set; }
        public bool? BootPartition { get; set; }
        public bool? PrimaryPartition { get; set; }
        public string Type { get; set; }
        public string VolumeLetter { get; set; }
        public bool IsOnline { get; set; } = true;
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();
    }
}
