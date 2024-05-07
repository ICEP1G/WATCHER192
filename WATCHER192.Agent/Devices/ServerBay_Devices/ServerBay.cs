using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.Services.StrategyServices;

namespace WATCHER192.Agent.Devices.ServerBay_Devices
{
    /// <summary>
    /// Represent a device which can manage storage in order to be used by servers or computers
    /// </summary>
    public class ServerBay : Device
    {
        public ServerBay(string name, string deviceType, string brand, string model) : base(name, deviceType)
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;
        }


        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public override string Brand { get; set; }
        public override string Model { get; set; }
        public override string OperatingSystem { get; set; }
        public override string Distribution { get; set; }
        public override DeviceConfiguration DeviceConfiguration { get; set; }

        public List<StoragePool> StoragePools { get; set; }

    }
}
