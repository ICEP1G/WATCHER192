using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs
{
    public class LinuxUserDTO : OSUserDTO
    {
        public override string OSType { get; init; } = "Linux";
    }
}
