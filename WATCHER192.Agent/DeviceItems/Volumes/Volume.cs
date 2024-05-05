using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems.Volumes
{
    public abstract class Volume
    {
        public string Name { get; set; }
        public float Size { get; set; }
        public string Status { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; }

    }
}
