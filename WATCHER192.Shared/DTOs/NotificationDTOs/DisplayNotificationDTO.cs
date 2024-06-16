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
        [Required]
        public string ClientName { get; set; }
        [Required]
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        [Required]
        public string NotificationType { get; set; }
        [Required]
        public string NotificationSeverity { get; set; }
        [Required]
        public string DeviceItem { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public DateTime DetectionDateOnAgent { get; set; }
        [Required]
        public bool ApplicationNotification { get; set; }
        [Required]
        public bool PushNotification { get; set; }
        [Required]
        public bool EmailNotification { get; set; }


    }
}
