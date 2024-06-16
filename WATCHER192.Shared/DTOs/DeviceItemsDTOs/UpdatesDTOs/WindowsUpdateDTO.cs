using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UpdatesDTOs
{
    public class WindowsUpdateDTO : OSUpdateDTO
    {
        public override string OSType { get; init; } = "Windows";
        public string Title { get; set; }
        public string Description { get; set; }
        public string Id { get; set; }
        public bool IsMandatory { get; set; }
        public string Type { get; set; }
        public bool IsBeta { get; set; }
        public bool RebootRequired { get; set; }
        public string AutoDownloadType { get; set; }
    }
}
