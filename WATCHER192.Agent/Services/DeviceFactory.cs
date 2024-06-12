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
using WATCHER192.Shared.DTOs.AgentConfiguration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Text.Json.Nodes;
using Newtonsoft.Json.Linq;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using Newtonsoft.Json;
using WATCHER192.Agent.Configuration;

namespace WATCHER192.Shared.Services
{
    public class DeviceFactory
    {
        private readonly AgentConfiguration _agentConfiguration;
        public DeviceFactory(AgentConfiguration agentConfiguration)
        {
            _agentConfiguration = agentConfiguration;
        }

        public Device CreateDevice(AgentInstallDeviceDTO deviceToInstall, IDeviceConfiguration deviceConfiguration = null, List<ServerBay> linkableServerBays = null, bool getSpecificInfoFromOSToo = false)
        {
            switch (deviceToInstall.DeviceType)
            {
                case "NAS":
                    switch (deviceToInstall.Brand) // Brand
                    {
                        case "QNAP":
                            switch (deviceToInstall.Model) // Model
                            {
                                case "TS-431P":
                                    if (deviceConfiguration is NAS_QNAP_Configuration qnapConfig)
                                    {
                                        NAS_QNAP_StrategyService qnapStategy = new(qnapConfig);
                                        NAS nas = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.Brand, deviceToInstall.Model, qnapConfig, qnapStategy);
                                        return nas;
                                    }
                                    break;
                                default:
                                    throw new DeviceNotExistingException($"The model {deviceToInstall.Model} for the brand {deviceToInstall.Brand} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"The model {deviceToInstall.Model} for the brand {deviceToInstall.Brand} doesn't exist in the application");
                    }
                    break;
                case "ServerBay":
                    switch (deviceToInstall.Brand) // Brand
                    {
                        case "DELL":
                            switch (deviceToInstall.Model) // Model
                            {
                                case "iDRAC 9":
                                    if (deviceConfiguration is ServerBay_DELL_iDRAC_Configuration dellIdracConfig)
                                    {
                                        ServerBay_DELL_iDRAC_StrategyService dellIdracStrategy = new(dellIdracConfig);
                                        ServerBay serverBay = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.Brand, deviceToInstall.Model, dellIdracConfig, dellIdracStrategy);
                                        return serverBay;
                                    }
                                    break;
                                default:
                                    throw new DeviceNotExistingException($"The model {deviceToInstall.Model} for the brand {deviceToInstall.Brand} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"This brand doesn't exist in the application : {deviceToInstall.Brand}");
                    }
                    break;
                case "VirtualDevice":
                    switch (deviceToInstall.OperatingSystem) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new(_agentConfiguration);
                            VirtualDevice virtualWindowsServer = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.OperatingSystem, deviceToInstall.Distribution, deviceToInstall.ServerOrComputer, windowsStrategy);
                            return virtualWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            VirtualDevice virtualLinuxServer = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.OperatingSystem, deviceToInstall.Distribution, deviceToInstall.ServerOrComputer, linuxStrategy);
                            return virtualLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {deviceToInstall.OperatingSystem}");
                    }
                case "PhysicalDevice":
                    switch (deviceToInstall.OperatingSystem) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new(_agentConfiguration);
                            PhysicalDevice physicalWindowsServer = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.OperatingSystem, deviceToInstall.Distribution, deviceToInstall.ServerOrComputer, windowsStrategy);
                            return physicalWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            PhysicalDevice physicalLinuxServer = new(deviceToInstall.Id, deviceToInstall.Name, deviceToInstall.DeviceType, deviceToInstall.OperatingSystem, deviceToInstall.Distribution, deviceToInstall.ServerOrComputer, linuxStrategy);
                            return physicalLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {deviceToInstall.OperatingSystem}");
                    }
                default:
                    break;
            }
            throw new DeviceUnknownException("Impossible to find the device. Verify that all parameters and strategies were correctly configured");

        }

        public Device InstanciateDevice(JObject jsonDevice)
        {
            jsonDevice.TryGetValue("Id", out JToken idToken);
            jsonDevice.TryGetValue("Name", out JToken nameToken);
            jsonDevice.TryGetValue("DeviceType", out JToken deviceTypeToken);
            jsonDevice.TryGetValue("Brand", out JToken brandToken);
            jsonDevice.TryGetValue("Model", out JToken modelToken);
            jsonDevice.TryGetValue("OperatingSystem", out JToken operatingSystemToken);
            jsonDevice.TryGetValue("Distribution", out JToken distributionToken);
            jsonDevice.TryGetValue("ServerOrComputer", out JToken serverOrComputerToken);

            int id = idToken.Value<int>();
            string name = nameToken.Value<string>();
            string deviceType = deviceTypeToken.Value<string>();
            string brand = brandToken?.Value<string>();
            string model = modelToken?.Value<string>();
            string operatingSystem = operatingSystemToken?.Value<string>();
            string distribution = distributionToken?.Value<string>();
            string serverOrComputer = serverOrComputerToken?.Value<string>();

            switch (deviceType)
            {
                case "NAS":
                    switch (brand) // Brand
                    {
                        case "QNAP":
                            switch (model) // Model
                            {
                                case "TS-431P":
                                    NAS_QNAP_Configuration qnapConfig = jsonDevice["DeviceConfiguration"].ToObject<NAS_QNAP_Configuration>();
                                    NAS_QNAP_StrategyService qnapStategy = new(qnapConfig);
                                    NAS nas = JsonConvert.DeserializeObject<NAS>(jsonDevice.ToString());
                                    nas.StrategyService = qnapStategy;
                                    return nas;
                                default:
                                    throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                    }
                    break;
                case "ServerBay":
                    switch (brand) // Brand
                    {
                        case "DELL":
                            switch (model) // Model
                            {
                                case "iDRAC 9":
                                    ServerBay_DELL_iDRAC_Configuration idracConfig = jsonDevice["ServerBay_DELL_iDRAC_Configuration"].ToObject<ServerBay_DELL_iDRAC_Configuration>();
                                    ServerBay_DELL_iDRAC_StrategyService idracStategy = new(idracConfig);
                                    ServerBay serverBay = new(id, name, deviceType, brand, model, idracConfig, idracStategy);
                                    return serverBay;
                                default:
                                    throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                            }
                            break;
                        default:
                            throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                    }
                    break;
                case "VirtualDevice":
                    switch (operatingSystem) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new(_agentConfiguration);
                            VirtualDevice virtualWindowsServer = JsonConvert.DeserializeObject<VirtualDevice>(jsonDevice.ToString());
                            virtualWindowsServer.StrategyService = windowsStrategy;
                            return virtualWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            VirtualDevice virtualLinuxServer = JsonConvert.DeserializeObject<VirtualDevice>(jsonDevice.ToString());
                            virtualLinuxServer.StrategyService = linuxStrategy;
                            return virtualLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {operatingSystem}");
                    }
                case "PhysicalDevice":
                    switch (operatingSystem) // OperatingSystem
                    {
                        case "Windows":
                            WindowsRelated_StrategyService windowsStrategy = new(_agentConfiguration);
                            PhysicalDevice physicalWindowsServer = JsonConvert.DeserializeObject<PhysicalDevice>(jsonDevice.ToString());
                            physicalWindowsServer.StrategyService = windowsStrategy;
                            return physicalWindowsServer;
                        case "Linux":
                            LinuxRelated_StrategyService linuxStrategy = new();
                            PhysicalDevice physicalLinuxServer = JsonConvert.DeserializeObject<PhysicalDevice>(jsonDevice.ToString());
                            physicalLinuxServer.StrategyService = linuxStrategy;
                            return physicalLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {operatingSystem}");
                    }
                default:
                    throw new DeviceUnknownException("Impossible to find the device. Verify that all parameters and strategies were correctly configured");
            }

        }
    }
}
