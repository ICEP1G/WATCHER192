using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Repositories;

namespace WATCHER192.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Watcher192Context _context;
        public IClientRepository ClientRepository { get; set; }
        public IDeviceRepository DeviceRepository { get; set; }
        public ILogRepository LogRepository { get; set; }
        public INotificationRepository NotificationRepository { get; set; }

        public UnitOfWork(Watcher192Context context)
        {
            _context = context;
        }


        public async Task<int> Complete()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
