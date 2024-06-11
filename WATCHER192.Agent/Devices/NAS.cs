using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NAS : Device
    {
        protected  INAS_StrategyService _strategyService;
        public INAS_StrategyService StrategyService
        {
            get { return _strategyService; }
            set { _strategyService = value; }
        }

        public NAS(int id, string name, string deviceType, string brand, string model, IDeviceConfiguration deviceConfiguration,  INAS_StrategyService strategyService) : base(id, name, deviceType)
        {
            Brand = brand;
            Model = model;
            DeviceConfiguration = deviceConfiguration;

            _strategyService = strategyService;
        }

        [JsonProperty(Order = 1)]
        public override int Id { get; set; }
        [JsonProperty(Order = 2)]
        public override string Name { get; set; }
        [JsonProperty(Order = 3)]
        public override string DeviceType { get; set; }
        [JsonProperty(Order = 4)]
        public string Brand { get; set; }
        [JsonProperty(Order = 5)]
        public string Model { get; set; }
        [JsonProperty(Order = 6)]
        public List<StoragePool> StoragePools { get; set; } = new();
        [JsonProperty(Order = 7)]
        public IDeviceConfiguration DeviceConfiguration { get; set; }


        public override async Task SetOnlyNecessaryMonitoredInformations()
        {
            await SetStoragePoolsInfo();
        }

        public override Task SetAllMonitoredInformations()
        {
            throw new NotImplementedException();
        }


        public async Task SetStoragePoolsInfo()
        {
            StoragePools = await _strategyService.GetStoragePoolsInfo();
        }


    }
}
