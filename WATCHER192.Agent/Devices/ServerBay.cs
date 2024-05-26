using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceSnapshots;
using WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which can manage storage in order to be used by servers or computers
    /// </summary>
    public class ServerBay : Device
    {
        protected readonly IServerBay_StrategyService _strategyService;

        public ServerBay(string name, string deviceType, string brand, string model, IServerBay_StrategyService strategyService) : base(name, deviceType)
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;

            _strategyService = strategyService;
        }


        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public List<StoragePool> StoragePools { get; set; } = new();

        public override IDeviceConfiguration DeviceConfiguration { get; set; }
        public override IDeviceSnapshot DeviceSnapshot { get; set; }


    }
}
