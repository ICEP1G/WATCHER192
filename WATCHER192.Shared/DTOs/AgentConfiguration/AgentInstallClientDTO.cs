using System.ComponentModel.DataAnnotations;

namespace WATCHER192.Shared.DTOs.AgentConfiguration
{
    /// <summary>
    /// Allow to be passed from the AGENT to the API in order to create a Client in a database
    /// </summary>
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
