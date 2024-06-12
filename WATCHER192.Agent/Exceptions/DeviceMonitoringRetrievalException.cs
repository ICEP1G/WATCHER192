using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceMonitoringRetrievalException : Exception
    {
        public DeviceMonitoringRetrievalException() { }

        public DeviceMonitoringRetrievalException(string message) : base(message)
        {

        }
    }
}
