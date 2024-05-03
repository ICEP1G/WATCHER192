using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Volumes;

namespace WATCHER192.Agent.Devices.NAS
{
    public class NAS_QNAP : NAS
    {
        public NAS_QNAP(string name, string deviceType, string brand, string model) : base(name, deviceType, brand, model)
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


        public override Task<List<StorageController>> GetStorageControllersInfoAsync()
        {
            throw new NotImplementedException();
        }

        public override Task<List<HardDrive>> GetHardDrivesInfoAsync()
        {
            throw new NotImplementedException();
        }

        public override Task<List<Volume>> GetVolumesInfoAsync()
        {
            throw new NotImplementedException();
        }
    }
}
