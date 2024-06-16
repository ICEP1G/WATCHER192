using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    public class LinuxLogDTO : OSLogDTO
    {

        public override string OSType { get; init; } = "Linux";
    }
}
