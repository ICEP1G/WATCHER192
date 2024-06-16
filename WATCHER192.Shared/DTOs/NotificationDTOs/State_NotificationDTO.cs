using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.NotificationDTOs
{
    public class State_NotificationDTO : CreateNotificationDTO
    {
        public bool IsOnline { get; set; }

        public override int ClientId { get; set; }
        public override string ClientName { get; set; }
        public override int DeviceId { get; set; }
        public override string DeviceName { get; set; }
        public override string DeviceType { get; set; }
        public override string NotificationType { get; set; } = "State";
        public override string DeviceItem { get; set; }
        public override string Title { get; set; }
        public override string Message { get; set; }

        public override string NotificationSeverity { get; set; }
        public override bool EnableApplicationNotification { get; set; }
        public override bool EnablePushNotification { get; set; }
        public override bool EnableEmailNotification { get; set; }


    }
}
