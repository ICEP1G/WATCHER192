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
        public Notification()
        {
        }


        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string ClientName { get; set; }
        [Required]
        [MaxLength(50)]
        public string DeviceName { get; set; }
        [Required]
        [MaxLength(100)]
        public string DeviceType { get; set; }
        [Required]
        [MaxLength(100)]
        public string Type { get; set; }
        [Required]
        [MaxLength(100)]
        public string Severity { get; set; }
        [Required]
        [MaxLength(100)]
        public string DeviceItem { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public DateTime DetectionDateOnAgent { get; set; }
        [Required]
        public DateTime CreationDate { get; set; }
        [Required]
        public bool ApplicationNotification { get; set; }
        [Required]
        public bool PushNotification { get; set; }
        [Required]
        public bool EmailNotification { get; set; }

        [Required]
        public int DeviceId { get; set; }
        public Device Device { get; set; }
    }
}
