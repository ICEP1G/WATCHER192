using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    public class DiskPartition
    {
        public DiskPartition(int logicalDiskNumber, int number, float size, float remainingSpace)
        {
            LogicalDiskNumber = logicalDiskNumber;
            Number = number;
            Size = size;
            RemainingSpace = remainingSpace;
        }


        public int LogicalDiskNumber { get; set; }
        public int Number { get; set; }
        public float Size { get; set; }
        public float RemainingSpace { get; set; }
        public string Type { get; set; }
        public bool? Bootable { get; set; }
        public bool? BootPartition { get; set; }
        public bool? PrimaryPartition { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }
}
