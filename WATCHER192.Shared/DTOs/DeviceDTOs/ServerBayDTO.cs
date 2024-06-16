using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which can manage storage in order to be used by servers or computers
    /// </summary>
    public class ServerBayDTO : DeviceDTO
    {
        public ServerBayDTO()
        {
        }


        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public List<StoragePoolDTO> StoragePools { get; set; }

    }
}
