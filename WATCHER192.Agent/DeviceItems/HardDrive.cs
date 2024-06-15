using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Services;
using WATCHER192.Shared.Notifications.NotificationConfigurations;


namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// A representation of a physical hard drive. (DiskDrive is the class used in the WMI)
    /// </summary>
    public class HardDrive
    {
        public HardDrive() 
        {
        }


        public int IndexNumber { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Type { get; set; }
        public float Size { get; set; }
        public string HealthStatus { get; set; }
        public string Temperature { get; set; }
        //public bool IsOnline { get; set; } = true;

        private bool isOnline = true;
        public bool IsOnline
        {
            get { return isOnline; }
            set
            {
                bool val = value;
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
