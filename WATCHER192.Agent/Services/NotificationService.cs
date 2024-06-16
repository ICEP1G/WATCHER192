using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.StateContainers;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Shared.Notifications.NotificationConfigurations;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Agent.Services
{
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



        //public static void CreateStateNotification(List<State_NotificationConfiguration> stateNotifConfigurations, bool isOnlineValue, int deviceId, string deviceName, string deviceItemName, string deviceItemIndex)
        //{
        //    List<State_NotificationDTO> stateNotificationList = new();

        //    foreach (State_NotificationConfiguration stateNotifConfig in stateNotifConfigurations)
        //    {
        //        if (stateNotifConfig.IsOnline == isOnlineValue)
        //        {
        //            State_NotificationDTO notification = new()
        //            {
        //                DeviceId = deviceId,
        //                DeviceName = deviceName,
        //                DeviceItem = deviceItemName,
        //                NotificationType = stateNotifConfig.NotificationType,
        //                IsOnline = isOnlineValue,
        //                NotificationSeverity = stateNotifConfig.NotificationSeverity,
        //                EnableApplicationNotification = stateNotifConfig.EnableApplicationNotification,
        //                EnablePushNotification = stateNotifConfig.EnablePushNotification,
        //                EnableEmailNotification = stateNotifConfig.EnableEmailNotification,
        //                Title = $"{deviceItemName} {deviceItemIndex} - State : {(isOnlineValue ? "Online" : "Offline" )}",
        //                Message = $"{deviceItemName} {deviceItemIndex} from {deviceItemName} is {(isOnlineValue ? "now online" : "offline")}.",
        //                DetectionDateOnAgent = DateTime.Now,
        //            };
        //            stateNotificationList.Add(notification);
        //        }
        //    }

        //    if (stateNotificationList.Count > 0)
        //        NotificationStateContainer.NotificationsList.AddRange(stateNotificationList);

        //}

        //public static void CreateRAIDHealthStatusNotification(List<RAIDHealthStatus_NotificationConfiguration> raidHealthNotifConfig, string raidHealthStatusValue, int deviceId, string deviceName, string deviceItemName, string deviceItemIndex)
        //{
        //    List<RAIDHealthStatus_NotificationDTO> raidHealthNotifList = new();

        //    foreach (RAIDHealthStatus_NotificationConfiguration raidHealthConfig in raidHealthNotifConfig)
        //    {
        //        if (raidHealthConfig.RAIDHealthStatus == raidHealthStatusValue)
        //        {
        //            RAIDHealthStatus_NotificationDTO notification = new()
        //            {
        //                DeviceId = deviceId,
        //                DeviceName = deviceName,
        //                DeviceItem = deviceItemName,
        //                NotificationType = raidHealthConfig.NotificationType,
        //                RAIDHealthStatus = raidHealthStatusValue,
        //                NotificationSeverity = raidHealthConfig.NotificationSeverity,
        //                EnableApplicationNotification = raidHealthConfig.EnableApplicationNotification,
        //                EnablePushNotification = raidHealthConfig.EnablePushNotification,
        //                EnableEmailNotification = raidHealthConfig.EnableEmailNotification,
        //                Title = $"{deviceItemName} {deviceItemIndex} - RAID Status : {raidHealthStatusValue}",
        //                Message = $"{deviceItemName} {deviceItemIndex} from {deviceItemName} is {raidHealthStatusValue}.",
        //                DetectionDateOnAgent = DateTime.Now,
        //            };
        //            raidHealthNotifList.Add(notification);
        //        }
        //    }

        //    if (raidHealthNotifList.Count > 0)
        //        NotificationStateContainer.NotificationsList.AddRange(raidHealthNotifList);

        //}

    }
}
