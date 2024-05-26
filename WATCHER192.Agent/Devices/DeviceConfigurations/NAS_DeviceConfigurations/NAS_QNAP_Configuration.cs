using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Helpers;

namespace WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations
{
    public class NAS_QNAP_Configuration : IDeviceConfiguration
    {

        public NAS_QNAP_Configuration(string snmpPassword, string snmpPrivPassword, string snmpCommunity, string snmpIpAddress, int snmpPort, string httpAddress, string userName, string password, SnmpHelper snmpHelper)
        {
            SnmpPassword = snmpPassword;
            SnmpPrivPassword = snmpPrivPassword;
            SnmpCommunity = snmpCommunity;
            SnmpIpAddress = snmpIpAddress;
            SnmpPort = snmpPort;
            HttpAddress = httpAddress;
            UserName = userName;
            Password = password;
            SnmpHelper = snmpHelper;
        }


        public string SnmpPassword { get; set; }
        public string SnmpPrivPassword { get; set; }
        public string SnmpCommunity { get; set; }
        public string SnmpIpAddress { get; set; }
        public int SnmpPort { get; set; }
        public string HttpAddress { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public SnmpHelper SnmpHelper { get; set; }
    }
}
