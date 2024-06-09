using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Data.Model
{
    public class Device
    {
        public Device(string name, string deviceType, int clientId)
        {
            Name = name;
            DeviceType = deviceType;
            ClientId = clientId;
        }


        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        public string DeviceType { get; set; }
        [MaxLength(50)]
        public string OperatingSystem { get; set; }
        [MaxLength(50)]
        public string Distribution { get; set; }
        [MaxLength(50)]
        public string ServerOrComputer { get; set; }
        [MaxLength(50)]
        public string Brand { get; set; }
        [MaxLength(50)]
        public string Model { get; set; }
        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public List<Log> Logs { get; set; }
        public List<Notification> Notifications { get; set; }
        public int? ParentDeviceId { get; set; }
        public Device ParentDevice { get; set; }
        public List<Device> NestedDevices { get; set; }

    }
}
