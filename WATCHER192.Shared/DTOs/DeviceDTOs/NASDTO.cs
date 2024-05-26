using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NASDTO : DeviceDTO
    {


        public NASDTO(string name, string deviceType, string brand, string model) : base(name, deviceType)
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;
        }


        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public override DeviceConfiguration DeviceConfiguration { get; set; }

        public List<StoragePool> StoragePools { get; set; }


    }
}
