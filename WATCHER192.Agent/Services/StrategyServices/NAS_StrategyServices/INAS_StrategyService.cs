using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.Devices.NAS;

namespace WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices
{
    public interface INAS_StrategyService
    {
        Task<List<StoragePool>> GetStoragePoolsInfo();
        List<StorageGroupController> GetStorageGroupControllersInfo();
        List<HardDrive> GetHardDrivesInfo();
    }
}
