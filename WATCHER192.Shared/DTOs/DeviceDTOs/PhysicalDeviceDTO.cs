using WATCHER192.Shared.DTOs.DeviceItemsDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which is a physical machine (server or computer). A physical device can be linked to ServerBays in order to retrieve their storage informations
    /// </summary>
    public class PhysicalDeviceDTO : VirtualDeviceDTO
    {
        public PhysicalDeviceDTO()
        {
        }

        public List<HardDriveDTO> HardDrives { get; set; } = new();
        public List<RAIDControllerDTO> RAIDControllers { get; set; } = new();
        public List<StoragePoolDTO> StoragePools { get; set; } = new();
        public List<ServerBayDTO> LinkableServerBays { get; set; } = new();

    }
}
