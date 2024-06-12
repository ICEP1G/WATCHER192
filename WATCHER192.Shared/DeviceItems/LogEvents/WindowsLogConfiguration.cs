using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DeviceItems.LogEvents
{
    public class WindowsLogConfiguration : OSLogConfiguration
    {
        public WindowsLogConfiguration()
        {
            
        }

        public override string OSType { get; init; } = "Windows";
        public override string Label { get; set; }
        public override DateTime CreationDate { get; set; }
        public override List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();
        public int WindowsEventId { get; set; }
        public string WindowsJournalName { get; set; }

    }
}
