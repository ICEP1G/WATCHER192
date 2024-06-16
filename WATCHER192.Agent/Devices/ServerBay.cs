using Newtonsoft.Json;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices;
using WATCHER192.Agent.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which can store the storage capacity from the physical servers (it can be linked to physical servers or working as a standalone device)
    /// </summary>
    public class ServerBay : Device
    {
        [JsonIgnore]
        public IServerBay_StrategyService StrategyService;

        public ServerBay()
        {
        }

        public ServerBay(int id, string name, string deviceType, string brand, string model, IDeviceConfiguration deviceConfiguration, IServerBay_StrategyService strategyService) : base(id, name, deviceType)
        {
            Brand = brand;
            Model = model;
            DeviceConfiguration = deviceConfiguration;

            StrategyService = strategyService;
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


        public override async Task AssignDeviceIdAndNameToEachNeededDeviceItems()
        {
            await Task.Run(() =>
            {
                foreach (StoragePool storagePool in StoragePools)
                {
                    storagePool.HardDrives.ForEach(hd => { hd.DeviceId = Id; hd.DeviceName = Name; });
                    storagePool.Volumes.ForEach(v => { v.DeviceId = Id; v.DeviceName = Name; });
                }
            });
        }


        public override Task SetSnapShotMonitoredInformations()
        {
            throw new NotImplementedException();
        }


        public override Task SetAllMonitoredInformations()
        {
            throw new NotImplementedException();
        }
    }
}
