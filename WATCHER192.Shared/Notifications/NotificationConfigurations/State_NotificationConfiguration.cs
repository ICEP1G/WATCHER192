using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    public class State_NotificationConfiguration : NotificationConfiguration
    {
        public override string NotificationType { get; init; } = "State";
        public override string NotificationSeverity { get; set; }
        public override bool EnableApplicationNotification { get; set; }
        public override bool EnablePushNotification { get; set; }
        public override bool EnableEmailNotification { get; set; }
        public string HealthStatus { get; set; }
    }
}
