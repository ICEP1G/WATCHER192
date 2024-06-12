using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Repositories;

namespace WATCHER192.Data
{
    public interface IUnitOfWork : IDisposable
    {
        IClientRepository ClientRepository { get; }
        IDeviceRepository DeviceRepository { get; }
        ILogRepository LogRepository { get; }
        INotificationRepository NotificationRepository { get; }

        Task<int> Complete();
    }
}
