using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceNotExistingException : Exception
    {
        public DeviceNotExistingException() { }

        public DeviceNotExistingException(string message) : base(message) 
        {

        }
    }
}
