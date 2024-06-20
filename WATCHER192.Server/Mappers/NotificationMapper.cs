using WATCHER192.Data.Model;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Server.Mappers
{
    public static class NotificationMapper
    {
        public static List<DisplayNotificationDTO> MapNotificationsToDisplayNotificationDTOs(List<Notification> notifications)
        {
            List<DisplayNotificationDTO> notificationDTOList = new();
            foreach (Notification notif in notifications)
            {
                DisplayNotificationDTO notifDTO = new()
                {
                    ClientName = notif.ClientName,
                    DeviceName = notif.DeviceName,
                    DeviceType = notif.DeviceType,
                    NotificationSeverity = notif.Severity,
                    DeviceItem = notif.DeviceItem,
                    NotificationType = notif.Type,
                    DetectionDateOnAgent = notif.DetectionDateOnAgent,
                    Title = notif.Title,
                    Message = notif.Message,
                    ApplicationNotification = notif.ApplicationNotification,
                    PushNotification = notif.PushNotification,
                    EmailNotification = notif.EmailNotification
                };
                notificationDTOList.Add(notifDTO);
            }
            return notificationDTOList;
        }
    }
}
