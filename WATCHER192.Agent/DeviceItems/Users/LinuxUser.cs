using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.DeviceItems.Users
{
    public class LinuxUser : OSUser
    {
        public override string OSType { get; init; } = "Linux";
    }
}
