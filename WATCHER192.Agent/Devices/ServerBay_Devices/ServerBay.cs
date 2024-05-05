using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Volumes;
using WATCHER192.Agent.Services.StrategyServices;

namespace WATCHER192.Agent.Devices.ServerBay_Devices
{
    /// <summary>
    /// Represent a device which can manage storage in order to be used by servers or computers
    /// </summary>
    public abstract class ServerBay : Device
    {
        public ServerBay(string name, string deviceType, string brand, string model) : base()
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
        public abstract Task GetHardDrivesInfoAsync();
        public abstract Task<List<Volume>> GetVolumesInfoAsync();

    }
}
