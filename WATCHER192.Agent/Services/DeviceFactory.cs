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
using WATCHER192.Agent.Exceptions;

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
                            switch (args[1]) // Model
                            {
                                case "TS-431P":
                                    if (deviceConfiguration is NAS_QNAP_Configuration qnapConfig)
                                    {
                                        NAS_QNAP_StrategyService qnapStategy = new(qnapConfig);
                                        NAS nas = new(deviceName, deviceType, args[0], args[1], qnapStategy);
                                        return nas;
                                    }
                                    break;
                                default:
                                    throw new DeviceNotExistingException($"The model {args[1]} for the brand {args[0]} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"The model {args[1]} for the brand {args[0]} doesn't exist in the application");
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
                                    throw new DeviceNotExistingException($"The model {args[1]} for the brand {args[0]} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"This brand doesn't exist in the application : {args[0]}");
                    }
                    break;
                case "VirtualDevice":
                    switch (args[0]) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new();
                            VirtualDevice virtualWindowsServer = new(deviceName, deviceType, args[0], args[1], args[2], windowsStrategy);
                            return virtualWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            VirtualDevice virtualLinuxServer = new(deviceName, deviceType, args[0], args[1], args[2], linuxStrategy);
                            return virtualLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {args[0]}");
                    }
                case "PhysicalDevice":
                    switch (args[0]) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new();
                            PhysicalDevice physicalWindowsServer = new(deviceName, deviceType, args[0], args[1], args[2], windowsStrategy);
                            return physicalWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            PhysicalDevice physicalLinuxServer = new(deviceName, deviceType, args[0], args[1], args[2], linuxStrategy);
                            return physicalLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {args[0]}");
                    }
                default:
                    break;
            }
            throw new DeviceUnknownException("Impossible to find the device. Verify that all parameters and strategies were correctly configured");

        }
    }
}
