using System.ComponentModel.DataAnnotations;

namespace WATCHER192.Shared.DTOs.AgentConfiguration
{
    /// <summary>
    /// Allow to be passed from the AGENT to the API in order to create a Device in a database
    /// </summary>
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
