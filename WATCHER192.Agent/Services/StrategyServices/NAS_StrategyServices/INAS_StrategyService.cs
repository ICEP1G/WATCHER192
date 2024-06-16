using WATCHER192.Agent.DeviceItems;

namespace WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices
{
    public interface INAS_StrategyService
    {
        Task<List<StoragePool>> GetStoragePoolsInfo();
    }
}
