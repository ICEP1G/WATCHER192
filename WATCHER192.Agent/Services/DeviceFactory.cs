using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices;
using WATCHER192.Agent.Devices.DeviceConfigurations.ServerBay_DeviceConfigurations.ServerBay_DELL_DeviceConfiguration;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using System.Runtime.Versioning;

namespace WATCHER192.Shared.Services
{
    public class DeviceFactory
    {
        public DeviceFactory()
        {
        }

        public Device CreateDevice(string deviceName, string deviceType, string[] args, IDeviceConfiguration deviceConfiguration, List<ServerBay> linkableServerBays = null, bool getSpecificInfoFromOSToo = false)
        {
            switch (deviceType)
            {
                case "NAS":
                    switch (args[0]) // Brand
                    {
                        case "QNAP":
                            if (deviceConfiguration is NAS_QNAP_Configuration qnapConfig)
                            {
                                NAS_QNAP_StrategyService qnapStategy = new(qnapConfig);
                                NAS nas = new(deviceName, deviceType, args[0], args[1], qnapStategy);
                                return nas;
                            }
                            break;
                        default:
                            break;
                    }
                    break;
                case "ServerBay":
                    switch (args[0]) // Brand
                    {
                        case "DELL":
                            switch (args[1]) // Model
                            {
                                case "iDRAC":
                                    if (deviceConfiguration is ServerBay_DELL_iDRAC_Configuration dellIdracConfig)
                                    {
                                        ServerBay_DELL_iDRAC_StrategyService dellIdracStrategy = new(dellIdracConfig);
                                        ServerBay serverBay = new(deviceName, deviceType, args[0], args[1], dellIdracStrategy);
                                        return serverBay;
                                    }
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                    break;
                case "VirtualDevice":
                    switch (args[0]) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new();
                            VirtualDevice virtualWindowsServer = new(deviceName, deviceType, args[0], args[1], args[2], windowsStrategy);
                            break;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            VirtualDevice virtualLinuxServer = new(deviceName, deviceType, args[0], args[1], args[2], linuxStrategy);
                            break;
                        default:
                            break;
                    }
                    break;
                case "PhysicalDevice":
                    switch (args[0]) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new();
                            VirtualDevice virtualWindowsServer = new(deviceName, deviceType, args[0], args[1], args[2], windowsStrategy);
                            break;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            VirtualDevice virtualLinuxServer = new(deviceName, deviceType, args[0], args[1], args[2], linuxStrategy);
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }


            throw new NotImplementedException();
        }
    }
}
