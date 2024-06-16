using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    public class LinuxLogConfigurationDTO : OSLogConfigurationDTO
    {
        public override string OSType { get; init; } = "Linux";
        public override string Label { get; set; }
        public List<string> LinuxEventContentInfo { get; set; }
        public override DateTime CreationDate { get; set; }
        public override List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();

    }

}
