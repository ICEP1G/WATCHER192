using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Model;

namespace WATCHER192.Data.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(Watcher192Context context) : base(context)
        {
        }

        public Watcher192Context _w192Context { get { return _context as Watcher192Context; } }

        public async Task<List<Notification>> GetAllByDateDesc()
        {
            return await _context.Set<Notification>().OrderByDescending(n => n.DetectionDateOnAgent).ToListAsync();
        }
    }
}
