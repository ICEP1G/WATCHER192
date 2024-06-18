using Newtonsoft.Json;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Services;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public class NAS : Device
    {
        [JsonIgnore]
        public INAS_StrategyService StrategyService;

        public NAS()
        {
        }

        public NAS(int id, string name, string deviceType, string brand, string model, IDeviceConfiguration deviceConfiguration,  INAS_StrategyService strategyService) : base(id, name, deviceType)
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
                    storagePool.DeviceId = Id;
                    storagePool.DeviceName = Name;
                    storagePool.HardDrives.ForEach(hd => { hd.DeviceId = Id; hd.DeviceName = Name; });
                    storagePool.Volumes.ForEach(v => { v.DeviceId = Id; v.DeviceName = Name; });
                }
            });
        }


        public override async Task SetSnapShotMonitoredInformations()
        {
            StoragePools = await StrategyService.GetStoragePoolsInfo();

            // Only used for the demo, later it will be possible to configure notifications in the client app
            foreach (StoragePool storagePool in StoragePools)
            {
                RAIDHealthStatus_NotificationConfiguration raidHealthNotifConfigDegraded = new()
                {
                    RAIDHealthStatus = "Degraded",
                    NotificationSeverity = "Warning",
                    EnableApplicationNotification = true,
                    EnablePushNotification = false,
                    EnableEmailNotification = false,
                    NotificationType = "RAIDHealthStatus"
                };
                storagePool.NotificationConfigurations.Add(raidHealthNotifConfigDegraded);

                RAIDHealthStatus_NotificationConfiguration raidHealthNotifConfigFailed = new()
                {
                    RAIDHealthStatus = "Failed",
                    NotificationSeverity = "Error",
                    EnableApplicationNotification = true,
                    EnablePushNotification = false,
                    EnableEmailNotification = false,
                    NotificationType = "RAIDHealthStatus"
                };
                storagePool.NotificationConfigurations.Add(raidHealthNotifConfigFailed);

                RAIDHealthStatus_NotificationConfiguration raidHealthNotifConfigGood = new()
                {
                    RAIDHealthStatus = "Good",
                    NotificationSeverity = "Information",
                    EnableApplicationNotification = true,
                    EnablePushNotification = false,
                    EnableEmailNotification = false,
                    NotificationType = "RAIDHealthStatus"
                };
                storagePool.NotificationConfigurations.Add(raidHealthNotifConfigGood);

                foreach (HardDrive hardDrive in storagePool.HardDrives)
                {
                    State_NotificationConfiguration stateNotifConfigOffline = new()
                    {
                        IsOnline = false,
                        NotificationSeverity = "Warning",
                        EnableApplicationNotification = true,
                        EnablePushNotification = false,
                        EnableEmailNotification = false,
                        NotificationType = "State"
                    };
                    hardDrive.NotificationConfigurations.Add(stateNotifConfigOffline);

                    State_NotificationConfiguration stateNotifConfigOnline = new()
                    {
                        IsOnline = true,
                        NotificationSeverity = "Information",
                        EnableApplicationNotification = true,
                        EnablePushNotification = false,
                        EnableEmailNotification = false,
                        NotificationType = "State"
                    };
                    hardDrive.NotificationConfigurations.Add(stateNotifConfigOnline);
                }
            }
        }

        public override async Task SetAllMonitoredInformations()
        {
            await SetStoragePoolsInfo();

        }

        public async Task SetStoragePoolsInfo()
        {
            List<StoragePool> retrievedStoragePools = await StrategyService.GetStoragePoolsInfo();

            // Update the IsOnline state for each volume on each StoragePools
            StoragePools.Join(retrievedStoragePools,
                    actualPool => new { actualPool.Id, actualPool.Index, actualPool.Name },
                    poolToCompare => new { poolToCompare.Id, poolToCompare.Index, poolToCompare.Name },
                    (actualPool, poolToCompare) => new { Actual = actualPool, ToCompare = poolToCompare }).ToList()
            .ForEach(pair =>
            {
                pair.Actual.RAIDHealthStatus = pair.ToCompare.RAIDHealthStatus;
                pair.Actual.RemainingSpace = pair.ToCompare.RemainingSpace;
                pair.Actual.HardDrives = DeviceItemsCompareService.AssignHardDrivesState(pair.Actual.HardDrives, pair.ToCompare.HardDrives, DeviceType);
                pair.Actual.HardDrives = DeviceItemsCompareService.AssignHardDrivesProperties(pair.Actual.HardDrives, pair.ToCompare.HardDrives, DeviceType);
                pair.Actual.Volumes = DeviceItemsCompareService.AssignVolumesState(pair.Actual.Volumes, pair.ToCompare.Volumes, DeviceType);
                pair.Actual.Volumes = DeviceItemsCompareService.AssignVolumesProperties(pair.Actual.Volumes, pair.ToCompare.Volumes, DeviceType);
            });

        }


    }
}
