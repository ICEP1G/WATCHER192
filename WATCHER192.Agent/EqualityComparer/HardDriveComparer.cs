using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.EqualityComparer
{
    public class HardDriveComparer : IEqualityComparer<HardDrive>
    {
        private Func<HardDrive, object> _propertySelector;

        public HardDriveComparer(Func<HardDrive, object> propertySelector)
        {
            _propertySelector = propertySelector;
        }

        public bool Equals(HardDrive x, HardDrive y)
        {
            return _propertySelector(x).Equals(_propertySelector(y));
        }

        public int GetHashCode(HardDrive obj)
        {
            return _propertySelector(obj).GetHashCode();
        }
    }
}
