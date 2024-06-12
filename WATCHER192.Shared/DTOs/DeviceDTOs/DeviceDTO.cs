using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class DeviceDTO
    {
        public DeviceDTO(string name, string deviceType)
        {
            Name = name;
            DeviceType = deviceType;
        }

        public string Name { get; set; }
        public string DeviceType { get; set; }

    }
}
