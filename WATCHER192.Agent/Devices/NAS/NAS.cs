using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Volumes;

namespace WATCHER192.Agent.Devices.NAS
{
    /// <summary>
    /// Represent a device which is a NAS (Network Attached Storage)
    /// </summary>
    public abstract class NAS : Device
    {
        public NAS(string name, string deviceType, string brand, string model) : base()
        {
            Name = name;
            DeviceType = deviceType;
            Brand = brand;
            Model = model;
        }


        public abstract string Brand { get; set; }
        public abstract string Model { get; set; }

        public abstract List<StorageController> StorageControllers { get; set; }
        public abstract List<HardDrive> HardDrives { get; set; }
        public abstract List<Volume> Volumes { get; set; }

        public abstract Task<List<StorageController>> GetStorageControllersInfoAsync();
        public abstract Task<List<HardDrive>> GetHardDrivesInfoAsync();
        public abstract Task<List<Volume>> GetVolumesInfoAsync();

    }
}
