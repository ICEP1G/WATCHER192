using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DeviceItems.LogEvents
{
    /// <summary>
    /// A log configuration representation from a monitored log (this is not a real log representation from the Windows Event Viewer or Linux)
    /// The goal of a LogConfiguration is to store the data needed to the agent in order to detect the retrieval of a specific log in the OS
    /// </summary>
    public abstract class OSLogConfiguration
    {
        public abstract string Label { get; set; }
        public abstract DateTime CreationDate { get; set; }
        public abstract List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }
}
