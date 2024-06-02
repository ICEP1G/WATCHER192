using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Services.StrategyServices
{
    public interface ISystemInfoStrategyService
    {
        List<StoragePool> GetStoragePoolsInfo();
        List<HardDrive> GetHardDrivesInfo();
        List<DiskPartition> GetDiskPartitionsInfo();
        List<Volume> GetVolumesinfo();
        string GetCPUInfo();
        string GetRAMInfo();
        string GetNetworkInfo();
    }
}
