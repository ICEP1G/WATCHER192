using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    public abstract class NotificationConfiguration
    {
        public string NotificationSeverity { get; set; }
        public bool EnableApplicationNotification { get; set; }
        public bool EnablePushNotification { get; set; }
        public bool EnableEmailNotification { get; set; }
    }
}
