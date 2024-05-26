using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Devices
{
    public class PhysicalDevice : VirtualDevice
    {
        private readonly bool _getSpecificInfoFromOSToo = false;

        /// <summary>
        /// Instanciate the PhysicalDevice by choosing the correct service depending of the operating system of the device
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="distribution"></param>
        /// <param name="osStrategyService"></param>
        public PhysicalDevice(string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService osStrategyService) : base(name, deviceType, operatingSystem, distribution, serverOrComputer, osStrategyService)
        {
        }

        /// <summary>
        /// When the device need to communicate with one or multiple ServerBay in order to retrieve informations differently or to retrieve more informations from these bays
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="distribution"></param>
        /// <param name="osStrategyService"></param>
        /// <param name="linkableServerBays"></param>
        public PhysicalDevice(string name, string deviceType, string operatingSystem, string distribution, string serverOrComputer, IOSRelated_StrategyService osStrategyService, List<ServerBay> linkableServerBays, bool getSpecificInfoFromOSToo) : base(name, deviceType, operatingSystem, distribution, serverOrComputer, osStrategyService)
        {
            LinkableServerBays = linkableServerBays;
            _getSpecificInfoFromOSToo = getSpecificInfoFromOSToo;
        }


        public List<StoragePool> StoragePools { get; set; } // Used when a StoragePool is created in the "storage space manager" in order to create RAID configuration instead of the "Disk Manager"
        public List<StorageGroupController> StorageGroupControllers { get; set; } = new(); // Used when RAID configuration is set for HardDrives with the "Disk Manager"
        public List<HardDrive> HardDrives { get; set; } = new();
        public List<ServerBay> LinkableServerBays { get; set; } = new();



    }
}
