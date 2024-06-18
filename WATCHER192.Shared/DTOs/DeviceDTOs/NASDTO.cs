using WATCHER192.Shared.DTOs.DeviceItemsDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NASDTO : DeviceDTO
    {
        public NASDTO()
        {
        }

        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public override int? ParentDeviceId { get; set; }
        public override List<int> NestedDeviceIds { get; set; }

        public List<StoragePoolDTO> StoragePools { get; set; }


    }
}
