using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications.NotificationConfigurations;


namespace WATCHER192.Agent.DeviceItems
{
    public class HardDrive
    {
        public HardDrive(int number, float size, string status) 
        {
            Number = number;
            Size = size;
            Status = status;
        }


        public int Number { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Type { get; set; }
        public float Size { get; set; }
        public string Status { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }

}
