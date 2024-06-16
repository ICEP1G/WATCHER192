using WATCHER192.Agent.Services;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.DeviceItems
{
    /// <summary>
    /// A representation of a storage pool which can link multiple hard drives to one or multiple volumes and managed by a single storage controller
    /// </summary>
    public class StoragePool
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public float Size { get; set; }
        public float? RemainingSpace { get; set; }
        private string raidHealthStatus;

        public string RAIDHealthStatus
        {
            get { return raidHealthStatus; }
            set
            {
                if (raidHealthStatus != value)
                {
                    List<RAIDHealthStatus_NotificationConfiguration> raidHealthStatusNotifConfig = NotificationConfigurations
                        .OfType<RAIDHealthStatus_NotificationConfiguration>()
                        .ToList();

                    if (raidHealthStatusNotifConfig.Count > 0)
                        NotificationService.CreateRAIDHealthStatusNotification(raidHealthStatusNotifConfig, value, DeviceId, DeviceName, nameof(StoragePool), Index.ToString());

                    raidHealthStatus = value;
                }
            }
        }
        public RAIDController RAIDController { get; set; }
        public List<HardDrive> HardDrives { get; set; }
        public List<Volume> Volumes { get; set; }
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public List<NotificationConfiguration> NotificationConfigurations { get; set; } = new();
    }
}
