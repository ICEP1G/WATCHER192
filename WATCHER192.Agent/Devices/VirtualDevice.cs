using Newtonsoft.Json;
using WATCHER192.Agent.Services;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.Devices
{
    /// <summary>
    /// Represent a device which is a virtual machine (server or computer)
    /// </summary>
    public class VirtualDevice : Device
    {
        [JsonIgnore]
        public IOSRelated_StrategyService StrategyService;

        public VirtualDevice()
        {
        }

        public VirtualDevice(int id, string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService strategyService) : base(id, name, deviceType)
        {

            OperatingSystem = operatingSystem;
            Distribution = distribution;
            ServerOrComputer = serverOrComputer;

            StrategyService = strategyService;
        }


        [JsonProperty(Order = 1)]
        public override int Id { get; set; }
        [JsonProperty(Order = 2)]
        public override string Name { get; set; }
        [JsonProperty(Order = 3)]
        public override string DeviceType { get; set; }
        [JsonProperty(Order = 4)]
        public string OperatingSystem { get; set; }
        [JsonProperty(Order = 5)]
        public string Distribution { get; set; }
        [JsonProperty(Order = 6)]
        public string ServerOrComputer { get; set; }

        [JsonProperty(Order = 8)]
        public List<DiskPartition> DiskPartitions { get; set; } = new();
        [JsonProperty(Order = 9)]
        public List<Volume> Volumes { get; set; } = new();
        [JsonProperty(Order = 10)]
        public CPU CPU { get; set; }
        [JsonProperty(Order = 11)]
        public RAM RAM { get; set; }
        [JsonProperty(Order = 12)]
        public Network Network { get; set; }
        [JsonProperty(Order = 13)]
        public List<OSUser> Users { get; set; } = new();
        [JsonProperty(Order = 14)]
        public List<OSLogConfiguration> LogConfigurations { get; set; } = new();
        [JsonProperty(Order = 15)]
        public List<OSUpdate> Updates { get; set; } = new();


        public override async Task AssignDeviceIdAndNameToEachNeededDeviceItems()
        {
            var partitionsTask = Task.Run(() => { DiskPartitions.ForEach(p => { p.DeviceId = Id; p.DeviceName = Name; }); });
            var volumesTask = Task.Run(() => { Volumes.ForEach(v => { v.DeviceId = Id; v.DeviceName = Name; }); });

            await Task.WhenAll(partitionsTask, volumesTask);
        }

        public override async Task SetSnapShotMonitoredInformations()
        {
            Task<List<DiskPartition>> partitionsTask = Task.Run(() => { return StrategyService.GetDiskPartitionsInfo(); });
            Task<List<Volume>> volumesTask = Task.Run(() => { return StrategyService.GetVolumesinfo();  });
            await Task.WhenAll(partitionsTask, volumesTask);

            DiskPartitions = partitionsTask.Result;
            Volumes = volumesTask.Result;

            foreach (Volume volume in Volumes)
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
                volume.NotificationConfigurations.Add(stateNotifConfigOffline);

                State_NotificationConfiguration stateNotifConfigOnline = new()
                {
                    IsOnline = true,
                    NotificationSeverity = "Information",
                    EnableApplicationNotification = true,
                    EnablePushNotification = false,
                    EnableEmailNotification = false,
                    NotificationType = "State"
                };
                volume.NotificationConfigurations.Add(stateNotifConfigOnline);
            }
        }

        public override async Task SetAllMonitoredInformations()
        {
            var partitionsTask =    Task.Run(() => { SetDiskPartition(); });
            var volumesTask =       Task.Run(() => { SetVolumes(); });
            var usersTask =         Task.Run(() => { SetUsers(); });
            var updateTask =        Task.Run(() => { SetUpdates(); });

            await Task.WhenAll(partitionsTask, volumesTask, usersTask, updateTask);
        }


        protected void SetDiskPartition()
        {
            List<DiskPartition> retrievedPartitions = StrategyService.GetDiskPartitionsInfo();
            DiskPartitions = DeviceItemsCompareService.AssignDiskPartitionsState(DiskPartitions, retrievedPartitions);
            DiskPartitions = DeviceItemsCompareService.AssignDiskPartitionsProperties(DiskPartitions, retrievedPartitions);
        }

        protected void SetVolumes()
        {
            List<Volume> retrievedVolumes = StrategyService.GetVolumesinfo();
            Volumes = DeviceItemsCompareService.AssignVolumesState(Volumes, retrievedVolumes, DeviceType);
            Volumes = DeviceItemsCompareService.AssignVolumesProperties(Volumes, retrievedVolumes, DeviceType);
        }

        protected void SetUsers()
        {
            Users = StrategyService.GetUsersInfo();
        }

        protected void SetUpdates()
        {
            Updates = StrategyService.GetUpdatesInfo();
        }


        protected void SetLogConfigurations(List<OSLogConfiguration> logConfigurations)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// This method doesn't assign logs to the device, instead it's retrieve all configured log monitored from the user and send it to the database
        /// </summary>
        /// <param name="logsFiltersInfo"></param>
        protected void GetMonitoredLogs(List<OSLogConfiguration> logsConfiguration)
        {
            throw new NotImplementedException();

            //List<OSlog> logs = StrategyService.GetLogsInfo(logsConfiguration);
            //if (logs is not null || logs.Count > 0)
            //{

            //}

        }


    }
}
