using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Logs;
using WATCHER192.Shared.DeviceItems.Updates;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Agent.Services.StrategyServices
{
    public interface ISystemManagementStrategyService
    {
        List<OSUser> GetUsersInfo();
        List<OSlog> GetLogsInfo(List<OSLogConfiguration> logConfigurations);
        List<OSUpdate> GetUpdatesInfo();
    }
}
