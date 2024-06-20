using Microsoft.AspNetCore.SignalR;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Server.Controllers;
using WATCHER192.Server.Exceptions;
using WATCHER192.Server.Hubs;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Server.Services
{
    public class NotificationService
    {
        private readonly IHubContext<WatcherHub> _hubContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CientController> _logger;

        public NotificationService(IHubContext<WatcherHub> hubContext, IUnitOfWork unitOfWork, ILogger<CientController> logger)
        {
            _hubContext = hubContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        /// <summary>
        /// Create the propers notifications in the database then send it to the client
        /// </summary>
        /// <param name="createNotifications"></param>
        /// <returns></returns>
        /// <exception cref="ClientNotFoundException"></exception>
        /// <exception cref="DeviceNotFoundException"></exception>
        /// <exception cref="NotificationException"></exception>
        public async Task CreateNotifications(List<CreateNotificationDTO> createNotifications)
        {
            List<Notification> notifications = new();
            foreach (CreateNotificationDTO notifDto in createNotifications)
            {
                string clientName = _unitOfWork.ClientRepository.GetByDeviceId(notifDto.DeviceId).Result.Name;
                if (clientName is null)
                    throw new ClientNotFoundException($"Impossible to find the client for the device {notifDto.DeviceName}");

                Device device = _unitOfWork.DeviceRepository.FindBy(d => d.Id == notifDto.DeviceId);
                if (device is null)
                    throw new DeviceNotFoundException($"Impossible to find the device for {notifDto.DeviceName}");

                string deviceType = device.DeviceType;
                if (deviceType == "PhysicalDevice" || deviceType == "VirtualDevice")
                {
                    deviceType = GetCorrectDeviceType(deviceType, device.ServerOrComputer);
                }

                Notification notification = new()
                {
                    ClientName = clientName,
                    DeviceId = notifDto.DeviceId,
                    DeviceName = notifDto.DeviceName,
                    DeviceType = deviceType,
                    DeviceItem = notifDto.DeviceItem,
                    Severity = notifDto.NotificationSeverity,
                    Type = notifDto.NotificationType,
                    Title = notifDto.Title,
                    Message = notifDto.Message,
                    DetectionDateOnAgent = notifDto.DetectionDateOnAgent,
                    ApplicationNotification = notifDto.EnableApplicationNotification,
                    PushNotification = notifDto.EnablePushNotification,
                    EmailNotification = notifDto.EnableEmailNotification
                };
                notifications.Add(notification);
            }

            if (notifications.Count > 0)
            {
                // Save the notifications in the database
                _unitOfWork.NotificationRepository.AddRange(notifications);
                int isAdded = await _unitOfWork.Complete();
                if (isAdded == 0)
                {
                    throw new NotificationException("Impossible to save the notifications in the database");
                }

                // Create the object which will be send to the client
                List<DisplayNotificationDTO> notifToDisplayList = new();
                foreach (Notification notif in notifications)
                {
                    DisplayNotificationDTO notifToDisplay = new()
                    {
                        ClientName = notif.ClientName,
                        DeviceName = notif.DeviceName,
                        DeviceType = notif.DeviceType,
                        DeviceItem = notif.DeviceItem,
                        NotificationSeverity = notif.Severity,
                        NotificationType = notif.Type,
                        DetectionDateOnAgent = notif.DetectionDateOnAgent,
                        Title = notif.Title,
                        Message = notif.Message,
                        ApplicationNotification = notif.ApplicationNotification,
                        PushNotification = notif.PushNotification,
                        EmailNotification = notif.EmailNotification
                    };
                    notifToDisplayList.Add(notifToDisplay);
                }

                if (notifToDisplayList.Count > 0)
                {
                    await SendNotifications(notifToDisplayList);
                }
            }
        }


        private string GetCorrectDeviceType(string deviceType, string serverOrComputer)
        {
            if (deviceType == "PhysicalDevice")
            {
                if (serverOrComputer == "Server")
                {
                    return "PhysicalServer";
                }
                return "PhysicalComputer";
            }
            else
            {
                if (serverOrComputer == "Server")
                {
                    return "VirtualServer";
                }
                return "VirtualComputer";
            }
        }


        /// <summary>
        /// Handle the sending of notifications properly
        /// </summary>
        /// <param name="notifications"></param>
        /// <returns></returns>
        public async Task SendNotifications(List<DisplayNotificationDTO> notifications)
        {
            IEnumerable<DisplayNotificationDTO> applicationNotifications = notifications.Where(n => n.ApplicationNotification == true);
            IEnumerable<DisplayNotificationDTO> pushNotifications = notifications.Where(n => n.PushNotification == true);
            IEnumerable<DisplayNotificationDTO> emailNotifications = notifications.Where(n => n.EmailNotification == true);

            if (applicationNotifications.Count() > 0)
            {
                // Send the notifications to the client app
                await _hubContext.Clients.All.SendAsync("NewApplicationNotifications", applicationNotifications);
            }

            if (pushNotifications.Count() > 0)
            {
                await SendPushNotification(pushNotifications);
            }

            if (emailNotifications.Count() > 0)
            {
                await SendEmailNotification(pushNotifications);
            }



        }

        public async Task SendPushNotification(IEnumerable<DisplayNotificationDTO> pushNotification)
        {
            throw new NotImplementedException();
        }

        public async Task SendEmailNotification(IEnumerable<DisplayNotificationDTO> emailNotification)
        {
            throw new NotImplementedException();
        }


    }
}
