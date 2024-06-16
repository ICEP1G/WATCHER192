using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.NotificationDTOs
{
    public abstract class CreateNotificationDTO
    {
        public abstract int ClientId { get; set; }
        public abstract string ClientName { get; set; }
        [Required]
        public abstract int DeviceId { get; set; }
        [Required]
        public abstract string DeviceName { get; set; }
        public abstract string DeviceType { get; set; }
        [Required]
        public abstract string NotificationType { get; set; }
        [Required]
        public abstract string DeviceItem { get; set; }
        [Required]
        public abstract string Title { get; set; }
        [Required]
        public abstract string Message { get; set; }
        [Required]
        public DateTime DetectionDateOnAgent { get; set; } = DateTime.Now;

        [Required]
        public abstract string NotificationSeverity { get; set; }
        [Required]
        public abstract bool EnableApplicationNotification { get; set; }
        [Required]
        public abstract bool EnablePushNotification { get; set; }
        [Required]
        public abstract bool EnableEmailNotification { get; set; }
    }
}
