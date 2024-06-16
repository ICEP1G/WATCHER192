using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Services;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// A representation from an hard drive partition. (DiskPartition is the class used in the WMI)
    /// </summary>
    public class DiskPartition
    {
        public DiskPartition()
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
        //public bool IsOnline { get; set; } = true;

        private bool isOnline = true;
        public bool IsOnline
        {
            get { return isOnline; }
            set
            {
                if (isOnline != value)
                {
                    List<State_NotificationConfiguration> stateNotifConfig = NotificationConfigurations
                        .OfType<State_NotificationConfiguration>()
                    .ToList();

                    if (stateNotifConfig.Count > 0)
                        NotificationService.CreateStateNotification(stateNotifConfig, value, DeviceId, DeviceName, nameof(HardDrive), IndexNumber.ToString());

                    isOnline = value;
                }
            }
        }

        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();
    }
}
