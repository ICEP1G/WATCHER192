using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    public class WindowsLogDTO : OSLogDTO
    {
        public override string OSType { get; init; } = "Windows";
        public string Journal { get; set; }
        public string Source { get; set; }
        public int EventId { get; set; }
        public string Level { get; set; }
        public string User { get; set; }
        public string OPCode { get; set; }
        public DateTime? TimeCreated { get; set; }
        public string Category { get; set; }
        public string KeyWords { get; set; }
        public string Computer { get; set; }
        public string Message { get; set; }
    }
}
