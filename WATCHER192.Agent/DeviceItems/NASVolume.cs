using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    public class NASVolume
    {
        public string Name { get; set; }
        public float Size { get; set; }
        public float? RemainingSpace { get; set; }
        public string HealthStatus { get; set; }

        public int PoolId { get; set; }
        public string PoolName { get; set; }

        public List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }
}
