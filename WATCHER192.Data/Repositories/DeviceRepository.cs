using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Model;

namespace WATCHER192.Data.Repositories
{
    public class DeviceRepository : Repository<Device>, IDeviceRepository
    {
        public DeviceRepository(Watcher192Context context) : base(context)
        {
        }

        public async Task<List<Device>> GetAllWithNestedDevicesByClientId(int clientId)
        {
            return await _context.Set<Device>()
                .Include(d => d.NestedDevices)
                .Where(d => d.ClientId == clientId)
                .ToListAsync();
        }

        public Watcher192Context _w192Context { get { return _context as Watcher192Context; } }

    }
}
