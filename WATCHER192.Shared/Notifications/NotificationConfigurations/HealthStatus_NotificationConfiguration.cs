
namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    public class HealthStatus_NotificationConfiguration : NotificationConfiguration
    {
        public override string NotificationType { get; init; } = "HealthStatus";
        public override string NotificationSeverity { get; set; }
        public override bool EnableApplicationNotification { get; set; }
        public override bool EnablePushNotification { get; set; }
        public override bool EnableEmailNotification { get; set; }
        public string HealthStatus { get; set; }
    }
}
