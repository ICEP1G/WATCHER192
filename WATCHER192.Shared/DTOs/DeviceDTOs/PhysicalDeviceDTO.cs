using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class PhysicalDeviceDTO : VirtualDeviceDTO
    {
        public PhysicalDeviceDTO(string name, string deviceType, string operatingSystem, string distribution) : base(name, deviceType, operatingSystem, distribution)
        {
        }


        public List<StorageGroupController> StorageGroupControllers { get; set; } = new(); // Used when RAID configuration is set for HardDrives with the  Windows or Linux tool
        public List<HardDrive> HardDrives { get; set; } = new();
        public List<ServerBayDTO> LinkableServerBays { get; set; } = new();
    }
}
