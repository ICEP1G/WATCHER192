using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public abstract class DeviceDTO
    {
        public DeviceDTO(string name, string deviceType)
        {
            Name = name;
            DeviceType = deviceType;
        }

        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }
        public abstract DeviceConfiguration DeviceConfiguration { get; set; }

    }
}
