using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceSnapshots;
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
        public VirtualDevice(string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService strategyService) : base(name, deviceType)
        {

            OperatingSystem = operatingSystem;
            Distribution = distribution;
            ServerOrComputer = serverOrComputer;

            _strategyService = strategyService;
        }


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
        public List<OSlog> Logs { get; set; } = new();
        public List<LogConfiguration> LogConfigurations { get; set; } = new();
        public List<OSUpdate> Updates { get; set; } = new();


        private void SetDiskPartition()
        {
            DiskPartitions.Clear();
            DiskPartitions = _strategyService.GetDiskPartitionsInfo();
        }

        private void SetVolumes()
        {
            Volumes.Clear();
            Volumes = _strategyService.GetVolumesinfo();
        }

        private void SetUsers()
        {
            Users.Clear();
            Users = _strategyService.GetUsersInfo();
        }

        private void SetLogs(List<Tuple<string, string>> logsFiltersInfo)
        {
            Logs.Clear();
            Logs = _strategyService.GetLogsInfo(logsFiltersInfo);
        }

        private void SetUpdates()
        {
            Updates.Clear();
            Updates = _strategyService.GetUpdatesInfo();
        }


        private void SetLogConfigurations(List<LogConfiguration> logConfigurations)
        {

        }


    }
}
