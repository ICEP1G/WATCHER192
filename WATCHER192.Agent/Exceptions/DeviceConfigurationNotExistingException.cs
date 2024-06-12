using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceConfigurationNotExistingException : Exception
    {
        public DeviceConfigurationNotExistingException() { }

        public DeviceConfigurationNotExistingException(string message) : base(message) 
        {
            
        }

    }
}
