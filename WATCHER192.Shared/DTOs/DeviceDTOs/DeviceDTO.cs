
namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a generic device (NAS, ServerBay, PhysicalDevice, VirtualDevice)
    /// </summary>
    public abstract class DeviceDTO
    {
        public DeviceDTO()
        { 
        }

        public abstract int Id { get; set; }
        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }
        public abstract int? ParentDeviceId { get; set; }
        public abstract List<int> NestedDeviceIds { get; set; }

    }
}
