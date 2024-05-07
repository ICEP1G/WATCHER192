using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Lextm.SharpSnmpLib;
using Lextm.SharpSnmpLib.Messaging;
using Lextm.SharpSnmpLib.Security;

namespace WATCHER192.Agent.Helpers
{
    public class SnmpHelper
    {
        public SnmpHelper()
        {
            
        }


        public List<Variable> SnmpBulkRequest(SnmpObjectParameter snmpParams, string oid)
        {
            List<Variable> result = new();
            Messenger.BulkWalk(VersionCode.V3,
                              new IPEndPoint(IPAddress.Parse(snmpParams.IpAddress), snmpParams.Port),
                              snmpParams.Community,
                              OctetString.Empty, // context name
                              new ObjectIdentifier(oid),
                              result,
                              10000,
                              10,
                              WalkMode.WithinSubtree,
                              snmpParams.Private,
                              snmpParams.Report);

            return result;
        }

    }



    public class SnmpObjectParameter
    {
        public SnmpObjectParameter(DESPrivacyProvider priv, OctetString community, string ipAddress, int port, ReportMessage reportMessage)
        {
            Private = priv;
            Community = community;
            IpAddress = ipAddress;
            Port = port;
            Report = reportMessage;
        }

        public DESPrivacyProvider Private { get; set; }
        public OctetString Community { get; set; }
        public string IpAddress { get; set; }
        public int Port { get; set; }
        public ReportMessage Report { get; set; }
    }
}
