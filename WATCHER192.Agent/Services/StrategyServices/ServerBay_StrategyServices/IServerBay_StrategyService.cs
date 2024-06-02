using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices
{
    public interface IServerBay_StrategyService
    {
        Task<List<StoragePool>> GetStoragePoolsInfo();
    }
}
