using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices;

namespace WATCHER192.Agent.Services
{
    public class DeviceFactory : IDeviceFactory
    {


        public Device CreateDevice(string device, string deviceType, string operatingSystem, string distribution, string brand, string model)
        {
            throw new NotImplementedException();
        }
    }
}
