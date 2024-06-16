using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Model;

namespace WATCHER192.Data.Repositories
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client> GetByName(string name);
        Task<Client> GetByDeviceId(int deviceId);
    }
}
