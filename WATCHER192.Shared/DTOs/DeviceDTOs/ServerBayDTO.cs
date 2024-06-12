using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which can manage storage in order to be used by servers or computers
    /// </summary>
    public class ServerBayDTO
    {
        public ServerBayDTO(string name, string deviceType, string brand, string model)
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;
        }


        public string Name { get; set; }
        public string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public List<StoragePool> StoragePools { get; set; }

    }
}
