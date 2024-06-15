using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Shared.Notifications;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.Devices
{
    public abstract class Device
    {
        public Device()
        {
        }

        public Device(int id, string name, string deviceType)
        {
            Id = id;
            Name = name;
            DeviceType = deviceType;
        }

        public abstract int Id { get; set; }
        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }

        public abstract Task AssignDeviceIdAndNameToEachNeededDeviceItems();
        public abstract Task SetSnapShotMonitoredInformations();
        public abstract Task SetAllMonitoredInformations();

        public virtual void SetNotificationConfigurations(List<NotificationConfiguration> notificationConfigurations)
        {

        }

    }
}
