using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;

namespace WATCHER192.Agent.Services.StrategyServices
{
    public interface ISystemManagementStrategyService
    {
        List<OSUser> GetUsersInfo();
        List<OSlog> GetLogsInfo();
        List<OSUpdate> GetUpdatesInfo();
    }
}
