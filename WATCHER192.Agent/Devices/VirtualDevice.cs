using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Logs;
using WATCHER192.Shared.DeviceItems.Updates;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Agent.Devices
{
    public class VirtualDevice : Device
    {
        protected readonly IOSRelated_StrategyService _strategyService;
        public VirtualDevice(int id, string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService strategyService) : base(id, name, deviceType)
        {

            OperatingSystem = operatingSystem;
            Distribution = distribution;
            ServerOrComputer = serverOrComputer;

            _strategyService = strategyService;
        }


        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string OperatingSystem { get; set; }
        public string Distribution { get; set; }
        public string ServerOrComputer { get; set; }

        public List<DiskPartition> DiskPartitions { get; set; } = new();
        public List<Volume> Volumes { get; set; } = new();
        public CPU CPU { get; set; }
        public RAM RAM { get; set; }
        public Network Network { get; set; }
        public List<OSUser> Users { get; set; } = new();
        public List<OSLogConfiguration> LogConfigurations { get; set; } = new();
        public List<OSUpdate> Updates { get; set; } = new();


        public override async Task SetOnlyNecessaryMonitoredInformations()
        {
            var partitionsTask = Task.Run(() => { SetDiskPartition(); });
            var volumesTask = Task.Run(() => { SetVolumes(); });

            await Task.WhenAll(partitionsTask, volumesTask);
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
            DiskPartitions.Clear();
            DiskPartitions = _strategyService.GetDiskPartitionsInfo();
        }

        protected void SetVolumes()
        {
            Volumes.Clear();
            Volumes = _strategyService.GetVolumesinfo();
        }

        protected void SetUsers()
        {
            Users.Clear();
            Users = _strategyService.GetUsersInfo();
        }

        protected void SetUpdates()
        {
            Updates.Clear();
            Updates = _strategyService.GetUpdatesInfo();
        }


        protected void SetLogConfigurations(List<OSLogConfiguration> logConfigurations)
        {

        }

        /// <summary>
        /// This method doesn't assign logs to the device, instead it's retrieve all configured log monitored from the user and send it to the database
        /// </summary>
        /// <param name="logsFiltersInfo"></param>
        protected void GetMonitoredLogs(List<OSLogConfiguration> logsConfiguration)
        {
            List<OSlog> logs = _strategyService.GetLogsInfo(logsConfiguration);
            if (logs is not null || logs.Count > 0)
            {

            }

        }


    }
}
