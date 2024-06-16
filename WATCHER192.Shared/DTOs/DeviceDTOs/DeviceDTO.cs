using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public abstract class DeviceDTO
    {
        public DeviceDTO()
        { 
        }


        public abstract int Id { get; set; }
        public abstract string Name { get; set; }
        public abstract string DeviceType { get; set; }

    }
}
