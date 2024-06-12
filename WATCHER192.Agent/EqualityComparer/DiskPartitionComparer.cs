using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.EqualityComparer
{
    public class DiskPartitionComparer : IEqualityComparer<DiskPartition>
    {
        private Func<DiskPartition, object> _propertySelector;

        public DiskPartitionComparer(Func<DiskPartition, object> propertySelector)
        {
            _propertySelector = propertySelector;
        }

        public bool Equals(DiskPartition x, DiskPartition y)
        {
            return _propertySelector(x).Equals(_propertySelector(y));
        }

        public int GetHashCode(DiskPartition obj)
        {
            return _propertySelector(obj).GetHashCode();
        }
    }
}
