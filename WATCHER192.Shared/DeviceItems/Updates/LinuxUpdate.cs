using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DeviceItems.Updates
{
    public class LinuxUpdate : OSUpdate
    {
        public LinuxUpdate()
        {
        }

        public override string OSType { get; init; } = "Linux";
        public string PackageName { get; set; }
        public string Version { get; set; }
        public string Size { get; set; }
        public string Description { get; set; }
        public string Dependencies { get; set; }
        public string Source { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Severity { get; set; }
        public string Status { get; set; }
    }
}
