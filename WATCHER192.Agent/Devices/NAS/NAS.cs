using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;

namespace WATCHER192.Agent.Devices.NAS
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NAS : Device
    {
        protected readonly INAS_StrategyService _nasStrategyService;
        public NAS(string name, string deviceType, string brand, string model, INAS_StrategyService nasStrategyService) : base(name, deviceType)
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;

            _nasStrategyService = nasStrategyService;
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
