using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    public class RAIDHealthStatus_NotificationConfiguration : NotificationConfiguration
    {
        public override string NotificationType { get; init; } = "RAIDHealthStatus";
        public override string NotificationSeverity { get; set; }
        public override bool EnableApplicationNotification { get; set; }
        public override bool EnablePushNotification { get; set; }
        public override bool EnableEmailNotification { get; set; }
        public string RAIDHealthStatus { get; set; }
    }
}
