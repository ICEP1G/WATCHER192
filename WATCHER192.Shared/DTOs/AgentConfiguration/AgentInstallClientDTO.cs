using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.DeviceDTOs;

namespace WATCHER192.Shared.DTOs.AgentConfiguration
{
    public class AgentInstallClientDTO
    {
        public AgentInstallClientDTO()
        {
        }

        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
    }

}
