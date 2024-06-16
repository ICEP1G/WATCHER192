using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Data.Model
{
    public class Log
    {
        public Log(string levelOfSeverity, string label, string informations, DateTime creationDateOnAgent, int deviceId)
        {
            LevelOfSeverity = levelOfSeverity;
            Label = label;
            Informations = informations;
            CreationDateOnAgent = creationDateOnAgent;
            DeviceId = deviceId;
        }


        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        public string LevelOfSeverity { get; set; }
        [Required]
        [MaxLength(100)]
        public string Label { get; set; }
        public int? WindowsEventViewerId { get; set; }
        public string WindowsEventViewerJournal { get; set; }
        public string LinuxEventContentInfo { get; set; }
        [Required]
        public string Informations { get; set; }
        [Required]
        public DateTime CreationDateOnAgent { get; set; }
        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public int DeviceId { get; set; }
        public Device Device { get; set; }
    }
}
