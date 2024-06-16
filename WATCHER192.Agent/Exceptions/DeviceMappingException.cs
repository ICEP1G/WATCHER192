using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceMappingException : Exception
    {
        public DeviceMappingException() { }

        public DeviceMappingException(string message) : base(message)
        {

        }
    }
}
