using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs
{
    /// <summary>
    /// Allow to manage informations about the RAID strategy configured on a storage pool or elsewhere (MSFT_StoragePool is the class used by the Storage Management and WMI classes on Windows)
    /// </summary>
    public class RAIDControllerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int RAIDLevel { get; set; }
        public int RAIDDiskCount { get; set; }
        public int[] RAIDCorrespondingDiskList { get; set; }
        public string RAIDHealthStatus { get; set; }
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();

    }
}
