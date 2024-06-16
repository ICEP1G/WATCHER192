using WATCHER192.Agent.StateContainers;
using WATCHER192.Shared.Notifications.NotificationConfigurations;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Agent.Services
{
    /// <summary>
    /// A static service which allow to create the correct nofification to send
    /// </summary>
    public static class NotificationService
    {
        public static void CreateStateNotification(List<State_NotificationConfiguration> stateNotifConfigurations, bool isOnlineValue, int deviceId, string deviceName, string deviceItemName, string deviceItemIndex)
        {
            List<CreateNotificationDTO> stateNotificationList = new();

            foreach (State_NotificationConfiguration stateNotifConfig in stateNotifConfigurations)
            {
                if (stateNotifConfig.IsOnline == isOnlineValue)
                {
                    CreateNotificationDTO notification = new()
                    {
                        DeviceId = deviceId,
                        DeviceName = deviceName,
                        DeviceItem = deviceItemName,
                        NotificationType = stateNotifConfig.NotificationType,
                        NotificationSeverity = stateNotifConfig.NotificationSeverity,
                        EnableApplicationNotification = stateNotifConfig.EnableApplicationNotification,
                        EnablePushNotification = stateNotifConfig.EnablePushNotification,
                        EnableEmailNotification = stateNotifConfig.EnableEmailNotification,
                        Title = $"{deviceItemName} {deviceItemIndex} - State : {(isOnlineValue ? "Online" : "Offline")}",
                        Message = $"{deviceItemName} {deviceItemIndex} from {deviceItemName} is {(isOnlineValue ? "now online" : "offline")}.",
                        DetectionDateOnAgent = DateTime.Now,
                    };
                    stateNotificationList.Add(notification);
                }
            }

            if (stateNotificationList.Count > 0)
                NotificationStateContainer.NotificationsList.AddRange(stateNotificationList);

        }

        public static void CreateRAIDHealthStatusNotification(List<RAIDHealthStatus_NotificationConfiguration> raidHealthNotifConfig, string raidHealthStatusValue, int deviceId, string deviceName, string deviceItemName, string deviceItemIndex)
        {
            List<CreateNotificationDTO> raidHealthNotifList = new();

            foreach (RAIDHealthStatus_NotificationConfiguration raidHealthConfig in raidHealthNotifConfig)
            {
                if (raidHealthConfig.RAIDHealthStatus == raidHealthStatusValue)
                {
                    CreateNotificationDTO notification = new()
                    {
                        DeviceId = deviceId,
                        DeviceName = deviceName,
                        DeviceItem = deviceItemName,
                        NotificationType = raidHealthConfig.NotificationType,
                        NotificationSeverity = raidHealthConfig.NotificationSeverity,
                        EnableApplicationNotification = raidHealthConfig.EnableApplicationNotification,
                        EnablePushNotification = raidHealthConfig.EnablePushNotification,
                        EnableEmailNotification = raidHealthConfig.EnableEmailNotification,
                        Title = $"{deviceItemName} {deviceItemIndex} - RAID Status : {raidHealthStatusValue}",
                        Message = $"{deviceItemName} {deviceItemIndex} from {deviceItemName} is {raidHealthStatusValue}.",
                        DetectionDateOnAgent = DateTime.Now,
                    };
                    raidHealthNotifList.Add(notification);
                }
            }

            if (raidHealthNotifList.Count > 0)
                NotificationStateContainer.NotificationsList.AddRange(raidHealthNotifList);

        }


    }
}
