using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Model;

namespace WATCHER192.Data.Repositories
{
    public class ClientRepository : Repository<Client>, IClientRepository
    {
        public ClientRepository(Watcher192Context context) : base(context)
        {
        }

        public Task<Client> GetByName(string name)
        {
            return _context.Set<Client>()
                .Include(c => c.Devices)
                .FirstOrDefaultAsync(x => x.Name == name);
        }

        public Watcher192Context _w192Context { get { return _context as Watcher192Context; } }

    }
}
