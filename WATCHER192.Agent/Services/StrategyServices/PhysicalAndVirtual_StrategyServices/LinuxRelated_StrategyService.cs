using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Logs;
using WATCHER192.Shared.DeviceItems.Updates;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices
{
    /// <summary>
    /// Represent a device which use Linux as Operating System.
    /// </summary>
    [SupportedOSPlatform("linux")]
    public class LinuxRelated_StrategyService : IOSRelated_StrategyService
    {
        public List<StoragePool> GetStoragePoolsInfo()
        {
            throw new NotImplementedException();
        }

        public virtual List<HardDrive> GetHardDrivesInfo()
        {
            throw new NotImplementedException();
        }

        public List<DiskPartition> GetDiskPartitionsInfo()
        {
            throw new NotImplementedException();
        }

        public List<Volume> GetVolumesinfo()
        {
            throw new NotImplementedException();
        }


        public virtual string GetCPUInfo()
        {
            throw new NotImplementedException();
        }

        public virtual string GetRAMInfo()
        {
            throw new NotImplementedException();
        }

        public virtual string GetNetworkInfo()
        {
            throw new NotImplementedException();
        }


        public virtual List<OSUser> GetUsersInfo()
        {
            throw new NotImplementedException();
        }

        public virtual List<OSlog> GetLogsInfo(List<OSLogConfiguration> logConfigurations)
        {
            throw new NotImplementedException();
        }

        public virtual List<OSUpdate> GetUpdatesInfo()
        {
            throw new NotImplementedException();
        }

    }
}
