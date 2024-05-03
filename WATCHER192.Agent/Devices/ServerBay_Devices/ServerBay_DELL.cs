using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Volumes;

namespace WATCHER192.Agent.Devices.ServerBay_Devices
{
    public class ServerBay_DELL : ServerBay
    {
        public ServerBay_DELL(string name, string deviceType, string brand, string model) : base(name, deviceType, brand, model)
        {
        }

        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public override string Brand { get; set; }
        public override string Model { get; set; }

        public override List<StorageController> StorageControllers { get; set; } = new();
        public override List<HardDrive> HardDrives { get; set; } = new();
        public override List<Volume> Volumes { get; set; } = new();

        public override DeviceConfiguration DeviceConfiguration { get; set; }


        public override async Task<List<StorageController>> GetStorageControllersInfoAsync()
        {
            throw new NotImplementedException();
        }

        public override async Task GetHardDrivesInfoAsync()
        {
            HardDrive hardDrive = new(0, 256.44f, "OK");
            HardDrive hardDrive2 = new(1, 256.44f, "WARNING");

            HardDrives.Add(hardDrive);
            HardDrives.Add(hardDrive2);
        }

        public override async Task<List<Volume>> GetVolumesInfoAsync()
        {
            throw new NotImplementedException();
        }

    }
}
