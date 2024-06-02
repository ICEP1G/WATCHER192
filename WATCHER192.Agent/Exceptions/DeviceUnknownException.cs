using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceUnknownException : Exception
    {
        public DeviceUnknownException() { }

        public DeviceUnknownException(string message) : base(message)
        {

        }

    }
}
