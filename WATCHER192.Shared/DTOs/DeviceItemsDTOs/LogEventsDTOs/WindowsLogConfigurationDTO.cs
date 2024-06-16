using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    public class WindowsLogConfigurationDTO : OSLogConfigurationDTO
    {
        public WindowsLogConfigurationDTO()
        {

        }

        public override string OSType { get; init; } = "Windows";
        public override string Label { get; set; }
        public override DateTime CreationDate { get; set; }
        public override List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();
        public int WindowsEventId { get; set; }
        public string WindowsJournalName { get; set; }

    }
}
