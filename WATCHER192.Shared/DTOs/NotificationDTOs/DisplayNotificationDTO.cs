using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.NotificationDTOs
{
    public class DisplayNotificationDTO
    {
        public string ClientName { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string NotificationType { get; set; }
        public string NotificationSeverity { get; set; }
        public string DeviceItem { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime DetectionDateOnAgent { get; set; }
        public bool ApplicationNotification { get; set; }
        public bool PushNotification { get; set; }
        public bool EmailNotification { get; set; }


    }
}
