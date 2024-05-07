using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;

namespace WATCHER192.Agent.Devices
{
    public class VirtualDevice : Device
    {
        protected readonly IOSRelated_StrategyService _osRelatedStrategyService;

        public VirtualDevice(string name, string deviceType, string operatingSystem, string distribution, IOSRelated_StrategyService osRelatedStrategyService) : base(name, deviceType)
        {

            OperatingSystem = operatingSystem;
            Distribution = distribution;

            _osRelatedStrategyService = osRelatedStrategyService;
        }


        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public override string OperatingSystem { get; set; }
        public override string Distribution { get; set; }
        public override string Brand { get; set; }
        public override string Model { get; set; }

        public List<DiskPartition> DiskPartitions { get; set; } = new();
        public List<Volume> Volumes { get; set; } = new();
        public CPU CPU { get; set; }
        public RAM RAM { get; set; }
        public Network Network { get; set; }
        public List<OSUser> Users { get; set; } = new();
        public List<OSlog> Logs { get; set; } = new();
        public List<LogConfiguration> LogConfigurations { get; set; } = new();
        public List<OSUpdate> Updates { get; set; } = new();

        public override DeviceConfiguration DeviceConfiguration { get; set; }

        public async Task GetDiskPartitionsinfo() => await Task.FromResult(_osRelatedStrategyService.GetDiskPartitionsInfo());
        public async Task GetVolumesinfo() => await Task.FromResult(_osRelatedStrategyService.GetVolumesinfo());
        public async Task GetCPUInfo() => await Task.FromResult(_osRelatedStrategyService.GetCPUInfo());
        public async Task GetRAMInfo() => await Task.FromResult(_osRelatedStrategyService.GetRAMInfo());
        public async Task GetNetworkInfo() => await Task.FromResult(_osRelatedStrategyService.GetNetworkInfo());
        public async Task GetUsersInfo() => await Task.FromResult(_osRelatedStrategyService.GetUsersInfo());
        public async Task<List<OSlog>> GetLogsInfo() => await Task.FromResult(_osRelatedStrategyService.GetLogsInfo());
        public async Task<List<OSUpdate>> GetUpdatesInfo() => await Task.FromResult(_osRelatedStrategyService.GetUpdatesInfo());

    }
}
