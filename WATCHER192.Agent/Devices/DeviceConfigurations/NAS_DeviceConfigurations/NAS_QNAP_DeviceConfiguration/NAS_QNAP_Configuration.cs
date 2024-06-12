using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Helpers;

namespace WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations
{
    public class NAS_QNAP_Configuration : IDeviceConfiguration
    {
        public NAS_QNAP_Configuration()
        {
        }

        public string DeviceDescription { get; set; } = "NAS_QNAP";
        [Required]
        public string SnmpIpAddress { get; set; }
        [Required]
        public int SnmpPort { get; set; }
        [Required]
        public string SnmpCommunity { get; set; }
        [Required]
        public string SnmpPassword { get; set; }
        [Required]
        public string SnmpPrivPassword { get; set; }
        [Required]
        public string HttpAddress { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }

    }
}
