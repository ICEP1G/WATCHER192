using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Data.Model
{
    public class Notification
    {
        public Notification(string type, string label, string message, DateTime creationDateOnAgent, int deviceId)
        {
            Type = type;
            Label = label;
            Message = message;
            CreationDateOnAgent = creationDateOnAgent;
            DeviceId = deviceId;
        }


        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        [MaxLength(100)]
        public string Label { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public DateTime CreationDateOnAgent { get; set; }
        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public int DeviceId { get; set; }
        public Device Device { get; set; }
    }
}
