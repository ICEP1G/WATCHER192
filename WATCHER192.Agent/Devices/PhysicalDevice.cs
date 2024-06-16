using Newtonsoft.Json;
using WATCHER192.Agent.Services;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which is a physical machine (server or computer). A physical device can be linked to ServerBays in order to retrieve their storage informations
    /// </summary>
    public class PhysicalDevice : VirtualDevice
    {
        private readonly bool _getSpecificInfoFromOSToo = false;

        public PhysicalDevice()
        {
        }

        /// <summary>
        /// Instanciate the PhysicalDevice by choosing the correct service depending of the operating system of the device
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="distribution"></param>
        /// <param name="osStrategyService"></param>
        public PhysicalDevice(int id,string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService osStrategyService) : base(id, name, deviceType, operatingSystem, distribution, serverOrComputer, osStrategyService)
        {
        }

        /// <summary>
        /// When the device need to communicate with one or multiple ServerBay in order to retrieve storage informations differently or to retrieve storage information from the ServerBays and from itself
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="distribution"></param>
        /// <param name="osStrategyService"></param>
        /// <param name="linkableServerBays"></param>
        public PhysicalDevice(int id, string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService osStrategyService, List<ServerBay> linkableServerBays, bool getSpecificInfoFromOSToo) : base(id, name, deviceType, operatingSystem, distribution, serverOrComputer, osStrategyService)
        {
            LinkableServerBays = linkableServerBays;
            _getSpecificInfoFromOSToo = getSpecificInfoFromOSToo;
        }


        [JsonProperty(Order = 7)]
        public List<HardDrive> HardDrives { get; set; } = new();
        [JsonProperty(Order = 16)]
        public List<StoragePool> StoragePools { get; set; } = new(); // Used when a StoragePool is created in the "storage space manager" in order to create RAID configuration instead of the "Disk Manager"
        [JsonProperty(Order = 17)]
        public List<RAIDController> RAIDControllers { get; set; } = new(); // Used when RAID configuration is set for HardDrives with the "Disk Manager"
        [JsonProperty(Order = 18)]
        public List<ServerBay> LinkableServerBays { get; set; } = new();


        public override async Task AssignDeviceIdAndNameToEachNeededDeviceItems()
        {
            var harddriveTask = Task.Run(() => { HardDrives.ForEach(h => { h.DeviceId = Id; h.DeviceName = Name; }); });
            await Task.WhenAll(base.AssignDeviceIdAndNameToEachNeededDeviceItems(), harddriveTask);
        }


        public override async Task SetSnapShotMonitoredInformations()
        {
            Task<List<HardDrive>> hardDriveTask = Task.Run(() => { return StrategyService.GetHardDrivesInfo(); });
            await Task.WhenAll(base.SetSnapShotMonitoredInformations(), hardDriveTask);

            // Only used for the demo, later it will be possbile to configure notifications in the client app
            HardDrives = hardDriveTask.Result;
            foreach (var hardDrive in HardDrives)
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


        public override async Task SetAllMonitoredInformations()
        {
            var harddriveTask = Task.Run(() => { SetHardDrives(); });
            await Task.WhenAll(base.SetAllMonitoredInformations(), harddriveTask);
        }


        private void SetHardDrives()
        {
            if (LinkableServerBays.Count <= 0)
            {
                List<HardDrive> retrievedHardDrives = StrategyService.GetHardDrivesInfo();
                HardDrives = DeviceItemsCompareService.AssignHardDrivesState(HardDrives, retrievedHardDrives, DeviceType);
                HardDrives = DeviceItemsCompareService.AssignHardDrivesProperties(HardDrives, retrievedHardDrives, DeviceType);

            }
        }


    }
}
