
namespace WATCHER192.Agent.Configuration
{
    /// <summary>
    /// A representation of the configuration file which is the same between all agents installed on all the monitored devices
    /// </summary>
    public class AgentConfiguration
    {
        public ConnectionStrings ConnectionStrings { get; set; }
        public List<string> DeviceType { get; set; }
        public ConfigurableDevice ConfigurableDevice { get; set; }
    }

    public class ConnectionStrings
    {
        public string apiConnection { get; set; }
    }


    public class ConfigurableDevice
    {
        public List<NASAvailable> NAS { get; set; }
        public List<ServerBayAvailable> ServerBay { get; set; }
        public List<ServerAndComputerAvailable> ServerAndComputer { get; set; }
    }

    public class NASAvailable
    {
        public string Brand { get; set; }
        public List<string> Models { get; set; }
    }

    public class ServerBayAvailable
    {
        public string Brand { get; set; }
        public List<string> Models { get; set; }
    }

    public class ServerAndComputerAvailable
    {
        public string OperatingSystem { get; set; }
        public List<string> Distributions { get; set; }
    }

}