using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;
using WATCHER192.Agent.Services;

namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// A representation of a volume which can be simple or assigned to multiple partitions if RAID is used. (LogicalDisk and Volume are class used by the Storage Management and WMI classes on Windows)
    /// </summary>
    public class Volume
    {
        public string Name { get; set; }
        public char? Letter { get; set; }
        public float Size { get; set; }
        public float? RemainingSpace { get; set; }
        //public string RAIDHealthStatus { get; set; }
        private string raidHealthStatus;

        public string RAIDHealthStatus
        {
            get { return raidHealthStatus; }
            set
            {
                if (raidHealthStatus != value)
                {
                    List<RAIDHealthStatus_NotificationConfiguration> raidHealthStatusNotifConfig = NotificationConfigurations
                        .OfType<RAIDHealthStatus_NotificationConfiguration>()
                        .ToList();

                    if (raidHealthStatusNotifConfig.Count > 0)
                        NotificationService.CreateRAIDHealthStatusNotification(raidHealthStatusNotifConfig, value, DeviceId, DeviceName, nameof(Volume), Letter.ToString());

                    raidHealthStatus = value;
                }
            }
        }

        public string HealthStatus { get; set; }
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
                        NotificationService.CreateStateNotification(stateNotifConfig, value, DeviceId, DeviceName, nameof(Volume), Letter.ToString());

                    isOnline = value;
                }
            }
        }

        public int DeviceId { get; set; }
        public string DeviceName { get; set; }

        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();

    }
}
