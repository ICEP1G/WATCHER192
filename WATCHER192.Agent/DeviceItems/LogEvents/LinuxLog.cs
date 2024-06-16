using WATCHER192.Agent.DeviceItems.Logs;

namespace WATCHER192.Agent.DeviceItems.LogEvents
{
    public class LinuxLog : OSlog
    {

        public override string OSType { get; init; } = "Linux";
    }
}
