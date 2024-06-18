using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UpdatesDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which is a virtual machine (server or computer)
    /// </summary>
    public class VirtualDeviceDTO : DeviceDTO
    {
        public VirtualDeviceDTO()
        {
        }

        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string OperatingSystem { get; set; }
        public string Distribution { get; set; }
        public string ServerOrComputer { get; set; }
        public override int? ParentDeviceId { get; set; }
        public override List<int> NestedDeviceIds { get; set; }

        public List<DiskPartitionDTO> DiskPartitions { get; set; } = new();
        public List<VolumeDTO> Volumes { get; set; } = new();
        public CPUDTO CPU { get; set; }
        public RAMDTO RAM { get; set; }
        public NetworkDTO Network { get; set; }
        public List<OSUserDTO> Users { get; set; } = new();
        public List<OSLogDTO> Logs { get; set; }
        public List<OSLogConfigurationDTO> LogConfigurations { get; set; } = new();
        public List<OSUpdateDTO> Updates { get; set; } = new();

    }
}
