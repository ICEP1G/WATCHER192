using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems.Logs;

namespace WATCHER192.Agent.DeviceItems.LogEvents
{
    public class LinuxLog : OSlog
    {

        public override string OSType { get; init; } = "Linux";
    }
}
