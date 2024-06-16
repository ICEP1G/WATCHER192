using WATCHER192.Agent.Devices;

namespace WATCHER192.Agent.Configuration
{
    /// <summary>
    /// Store the list of all devices monitored by the agent
    /// </summary>
    public class DevicesSnapshots
    {
        public List<Device> DeviceSnapshotList { get; set; }
    }
}
