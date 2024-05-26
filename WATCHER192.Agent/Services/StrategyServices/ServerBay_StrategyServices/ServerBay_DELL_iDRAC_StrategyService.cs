using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices.DeviceConfigurations.ServerBay_DeviceConfigurations.ServerBay_DELL_DeviceConfiguration;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices
{
    public class ServerBay_DELL_iDRAC_StrategyService : IServerBay_StrategyService
    {

        public ServerBay_DELL_iDRAC_StrategyService(ServerBay_DELL_iDRAC_Configuration serverBayConfig)
        {
            
        }

        public Task<List<StoragePool>> GetStoragePoolsInfo()
        {
            throw new NotImplementedException();
        }
    }
}
