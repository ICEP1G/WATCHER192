using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DeviceItems.Users
{
    public class WindowsUser : OSUser
    {
        public override string OSType { get; init; } = "Windows";
        public string Name { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsDisabled { get; set; }
        public List<string> UserGroups { get; set; }
    }
}
