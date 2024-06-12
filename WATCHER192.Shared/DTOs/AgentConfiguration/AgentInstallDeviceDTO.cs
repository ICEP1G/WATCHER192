using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.DTOs.AgentConfiguration
{
    public class AgentInstallDeviceDTO
    {
        [Required]
        public int ClientId { get; set; }
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string DeviceType { get; set; }
        [MaxLength(50)]
        public string OperatingSystem { get; set; }
        [MaxLength(50)]
        public string Distribution { get; set; }
        [MaxLength(50)]
        public string Brand { get; set; }
        [MaxLength(50)]
        public string Model { get; set; }
        [MaxLength(50)]
        public string ServerOrComputer { get; set; }

        public int? ParentDeviceId { get; set; }
    }
}
