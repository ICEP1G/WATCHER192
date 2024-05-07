using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.Devices.ServerBay_Devices;
using WATCHER192.Agent.Services.StrategyServices;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;

namespace WATCHER192.Agent.Devices
{
    public class PhysicalDevice : VirtualDevice
    {
        protected readonly bool _getSpecificInfoFromOSToo = false;

        /// <summary>
        /// Instanciate the PhysicalDevice by choosing the correct service depending of the operating system of the device.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="osRelatedStrategyService"></param>
        public PhysicalDevice(string name, string deviceType, string operatingSystem, string distribution, IOSRelated_StrategyService osRelatedStrategyService) : base(name, deviceType, operatingSystem, distribution, osRelatedStrategyService)
        {
        }

        /// <summary>
        /// When the device need to communicate with multiple other server bays in order to retrieve informations differently or to retrieve more informations from these bays
        /// </summary>
        /// <param name="name"></param>
        /// <param name="deviceType"></param>
        /// <param name="operatingSystem"></param>
        /// <param name="distribution"></param>
        /// <param name="osRelatedStrategyService"></param>
        /// <param name="listOflinkableServerBay"></param>
        /// <param name="getSpecificInfoFromOSToo"></param>
        public PhysicalDevice(string name, string deviceType, string operatingSystem, string distribution, IOSRelated_StrategyService osRelatedStrategyService, List<ServerBay> listOflinkableServerBay, bool getSpecificInfoFromOSToo) : base(name, deviceType, operatingSystem, distribution, osRelatedStrategyService)
        {

            LinkableServerBays = listOflinkableServerBay;
            _getSpecificInfoFromOSToo = getSpecificInfoFromOSToo;
        }


        public List<StorageGroupController> StorageControllers { get; set; } = new(); // Used when RAID configuration is set for HardDrives with the  Windows or Linux tool
        public List<HardDrive> HardDrives { get; set; } = new();
        public List<ServerBay> LinkableServerBays { get; set; } = new();


        /// <summary>
        /// Fetch the hard drives from either the Operating System or the linkable devices or even both depending on what was defined in the configuration file.
        /// </summary>
        /// <returns></returns>
        public async Task GetHardDrivesInfo()
        {
            if (LinkableServerBays.Count > 0)
            {
                // Fetch HardDrives from the Operating System
                if (_getSpecificInfoFromOSToo is true)
                {
                    HardDrives = await Task.FromResult(_osRelatedStrategyService.GetHardDrivesInfo());
                }

                //// Fetch HardDrives from all linkable devices
                //foreach (ServerBay serverBay in LinkableServerBays)
                //{
                //    await serverBay.GetHardDrivesInfoAsync();
                //}
            }
            else
            {
                // Fetch HardDrives from the Operating System
                HardDrives = await Task.FromResult(_osRelatedStrategyService.GetHardDrivesInfo());
            }

        }

        public async Task GetStorageControllersInfo() { }


    }
}
