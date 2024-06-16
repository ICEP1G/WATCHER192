using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;


namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs
{
    /// <summary>
    /// A representation of a physical hard drive. (DiskDrive is the class used in the WMI)
    /// </summary>
    public class HardDriveDTO
    {
        public HardDriveDTO()
        {
        }


        public int IndexNumber { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Type { get; set; }
        public float Size { get; set; }
        public string HealthStatus { get; set; }
        public string Temperature { get; set; }
        public bool IsOnline { get; set; } = true;
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();


    }

}
