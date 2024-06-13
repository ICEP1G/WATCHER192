using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.Notifications
{
    public class Notification
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string NotificationType { get; set; }
        public string DeviceItem { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime DetectionDateOnAgent { get; set; } = DateTime.Now;
    }
}
