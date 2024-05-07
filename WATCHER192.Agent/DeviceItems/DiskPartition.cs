using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// A representation from an hard drive partition. (DiskPartition is the class used in the WMI)
    /// </summary>
    public class DiskPartition
    {
        public DiskPartition(int hardDriveIndexNumber, int indexNumber, float size)
        {
            HardDriveIndexNumber = hardDriveIndexNumber;
            IndexNumber = indexNumber;
            Size = size;
        }


        public int HardDriveIndexNumber { get; set; }
        public int IndexNumber { get; set; }
        public string Name { get; set; }
        public float Size { get; set; }
        public string HealthStatus { get; set; }
        public bool? Bootable { get; set; }
        public bool? BootPartition { get; set; }
        public bool? PrimaryPartition { get; set; }
        public string Type { get; set; }
        public string SerialNumber { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }
}
