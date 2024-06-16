
namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    public class DetectedLog_NotificationConfiguration : NotificationConfiguration
    {
        public override string NotificationType { get; init; } = "DetectedLog";
        public override string NotificationSeverity { get; set; }
        public override bool EnableApplicationNotification { get; set; }
        public override bool EnablePushNotification { get; set; }
        public override bool EnableEmailNotification { get; set; }
        public int NumberOfLogs { get; set; }
        public int ScopeInterval { get; set; }
    }
}
