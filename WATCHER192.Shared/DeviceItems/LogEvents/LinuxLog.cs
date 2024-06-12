using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems.Logs;

namespace WATCHER192.Shared.DeviceItems.LogEvents
{
    public class LinuxLog : OSlog
    {

        public override string OSType { get; init; } = "Linux";
    }
}
