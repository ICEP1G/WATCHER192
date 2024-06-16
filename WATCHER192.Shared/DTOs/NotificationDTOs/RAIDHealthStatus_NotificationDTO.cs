using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.NotificationDTOs
{
    public class RAIDHealthStatus_NotificationDTO
    {
        public string RAIDHealthStatus { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string NotificationType { get; set; } = "RAIDHealthStatus";
        public string DeviceItem { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }

        public string NotificationSeverity { get; set; }
        public bool EnableApplicationNotification { get; set; }
        public bool EnablePushNotification { get; set; }
        public bool EnableEmailNotification { get; set; }
    }
}
