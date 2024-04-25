using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Data.Model
{
    public class Client
    {
        public Client(string name)
        {
            Name = name;
        }


        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        public DateTime CreationDate { get; set; }

        public List<Device> Devices { get; set; }

    }
}
