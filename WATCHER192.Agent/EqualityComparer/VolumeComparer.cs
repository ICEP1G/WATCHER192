using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.EqualityComparer
{
    public class VolumeComparer : IEqualityComparer<Volume>
    {
        private Func<Volume, object> _propertySelector;

        public VolumeComparer(Func<Volume, object> propertySelector)
        {
            _propertySelector = propertySelector;
        }

        public bool Equals(Volume x, Volume y)
        {
            return _propertySelector(x).Equals(_propertySelector(y));
        }

        public int GetHashCode(Volume obj)
        {
            return _propertySelector(obj).GetHashCode();
        }
    }
}
