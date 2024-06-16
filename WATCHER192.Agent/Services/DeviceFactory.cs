using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;
using WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices;
using WATCHER192.Agent.Devices.DeviceConfigurations.ServerBay_DeviceConfigurations.ServerBay_DELL_DeviceConfiguration;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Agent.Exceptions;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using Newtonsoft.Json.Linq;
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


        /// <summary>
        /// Create a specific device by checking differents information passed as parameter
        /// </summary>
        /// <param name="deviceToInstall"></param>
        /// <param name="deviceConfiguration"></param>
        /// <param name="linkableServerBays"></param>
        /// <param name="getSpecificInfoFromOSToo"></param>
        /// <returns></returns>
        /// <exception cref="DeviceNotExistingException"></exception>
        /// <exception cref="DeviceUnknownException"></exception>
        public Device CreateDevice(AgentInstallDeviceDTO deviceToInstall, IDeviceConfiguration deviceConfiguration = null, List<ServerBay> linkableServerBays = null, bool getSpecificInfoFromOSToo = false)
        {
            switch (deviceToInstall.DeviceType)
            {
                case "NAS":
                    switch (deviceToInstall.Brand)
                    {
                        case "QNAP":
                            switch (deviceToInstall.Model)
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
                    switch (deviceToInstall.Brand)
                    {
                        case "DELL":
                            switch (deviceToInstall.Model)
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
                    switch (deviceToInstall.OperatingSystem)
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
                    switch (deviceToInstall.OperatingSystem)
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


        /// <summary>
        /// Instanciate a specific device by checking it's informations from a json
        /// </summary>
        /// <param name="jsonDevice"></param>
        /// <returns></returns>
        /// <exception cref="DeviceNotExistingException"></exception>
        /// <exception cref="DeviceUnknownException"></exception>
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
                    switch (brand)
                    {
                        case "QNAP":
                            switch (model)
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
                        default:
                            throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                    }
                case "ServerBay":
                    switch (brand)
                    {
                        case "DELL":
                            switch (model)
                            {
                                case "iDRAC 9":
                                    ServerBay_DELL_iDRAC_Configuration idracConfig = jsonDevice["ServerBay_DELL_iDRAC_Configuration"].ToObject<ServerBay_DELL_iDRAC_Configuration>();
                                    ServerBay_DELL_iDRAC_StrategyService idracStategy = new(idracConfig);
                                    ServerBay serverBay = new(id, name, deviceType, brand, model, idracConfig, idracStategy);
                                    return serverBay;
                                default:
                                    throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                            }
                        default:
                            throw new DeviceNotExistingException($"The model {model} for the brand {brand} doesn't exist in the application");
                    }
                case "VirtualDevice":
                    switch (operatingSystem)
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
                    switch (operatingSystem)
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
