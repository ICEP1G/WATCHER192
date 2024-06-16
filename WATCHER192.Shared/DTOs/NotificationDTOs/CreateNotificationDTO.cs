using System.ComponentModel.DataAnnotations;

namespace WATCHER192.Shared.DTOs.NotificationDTOs
{
    /// <summary>
    /// Allow to be passed from the AGENT to the API in order to create a Notification in a database
    /// </summary>
    public class CreateNotificationDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        [Required]
        public int DeviceId { get; set; }
        [Required]
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        [Required]
        public string NotificationType { get; set; }
        [Required]
        public string DeviceItem { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public DateTime DetectionDateOnAgent { get; set; } = DateTime.Now;

        [Required]
        public string NotificationSeverity { get; set; }
        [Required]
        public bool EnableApplicationNotification { get; set; }
        [Required]
        public bool EnablePushNotification { get; set; }
        [Required]
        public bool EnableEmailNotification { get; set; }
    }
}
