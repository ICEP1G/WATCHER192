using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Data.Model;

namespace WATCHER192.Data.Repositories
{
    public interface IDeviceRepository : IRepository<Device>
    {
        Task<List<Device>> GetAllWithNestedDevicesByClientId(int clientId);
    }
}
