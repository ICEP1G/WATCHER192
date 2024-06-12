using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class DeviceSnapshotNotExistingException : Exception
    {
        public DeviceSnapshotNotExistingException() { }

        public DeviceSnapshotNotExistingException(string message) : base(message)
        {

        }
    }
}
