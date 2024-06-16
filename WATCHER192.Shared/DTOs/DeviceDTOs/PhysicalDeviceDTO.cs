using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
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
