using System.Net;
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

        /// <summary>
        /// Allow to send an SNMP request which retrieve all elements + their recursive ones from a specific OID
        /// </summary>
        /// <param name="snmpParams"></param>
        /// <param name="oid"></param>
        /// <returns></returns>
        public List<Variable> SnmpBulkRequest(SnmpObjectParameter snmpParams, string oid)
        {
            List<Variable> result = new();

            try
            {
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
            }
            catch (Lextm.SharpSnmpLib.Messaging.TimeoutException ex)
            {
                Console.WriteLine($"SNMP request timed out: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                // Handle other exceptions here
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }

            return result;
        }

    }

    /// <summary>
    /// The parameters to pass with each SNMP request
    /// </summary>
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
