using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NAS : Device
    {
        protected readonly INAS_StrategyService _strategyService;

        public NAS(int id, string name, string deviceType, string brand, string model, IDeviceConfiguration deviceConfiguration,  INAS_StrategyService strategyService) : base(id, name, deviceType)
        {
            Brand = brand;
            Model = model;
            DeviceConfiguration = deviceConfiguration;

            _strategyService = strategyService;
        }


        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public List<StoragePool> StoragePools { get; set; } = new();
        public IDeviceConfiguration DeviceConfiguration { get; set; }


        public override Task SetOnlyNecessaryMonitoredInformations()
        {
            throw new NotImplementedException();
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
