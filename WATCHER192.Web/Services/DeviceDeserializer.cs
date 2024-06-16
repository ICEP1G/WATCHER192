using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.Exceptions;

namespace WATCHER192.Web.Services
{
    public static class DeviceDeserializer
    {
        /// <summary>
        /// Deserialize a json to a specific device by checking it's informations
        /// </summary>
        /// <param name="jsonDevice"></param>
        /// <returns></returns>
        /// <exception cref="DeviceNotExistingException"></exception>
        /// <exception cref="DeviceUnknownException"></exception>
        public static DeviceDTO DeserializeIntoProperDevice(JObject jsonDevice)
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
                                    NASDTO nas = JsonConvert.DeserializeObject<NASDTO>(jsonDevice.ToString());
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
                                    ServerBayDTO serverBay = new();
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
                            VirtualDeviceDTO virtualWindowsServer = JsonConvert.DeserializeObject<VirtualDeviceDTO>(jsonDevice.ToString());
                            return virtualWindowsServer;
                        case "Linux":
                            VirtualDeviceDTO virtualLinuxServer = JsonConvert.DeserializeObject<VirtualDeviceDTO>(jsonDevice.ToString());
                            return virtualLinuxServer;
                        default:
                            throw new DeviceNotExistingException($"This type of OS doesn't exist in the application : {operatingSystem}");
                    }
                case "PhysicalDevice":
                    switch (operatingSystem)
                    {
                        case "Windows":
                            PhysicalDeviceDTO physicalWindowsServer = JsonConvert.DeserializeObject<PhysicalDeviceDTO>(jsonDevice.ToString());
                            return physicalWindowsServer;
                        case "Linux":
                            PhysicalDeviceDTO physicalLinuxServer = JsonConvert.DeserializeObject<PhysicalDeviceDTO>(jsonDevice.ToString());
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
