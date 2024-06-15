using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Exceptions;
using WATCHER192.Agent.Services;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.Services;
using Microsoft.Extensions.DependencyInjection;
using WATCHER192.Agent.Configuration;

namespace WATCHER192.Agent.Agent
{
    public class AgentDeviceCreation : IDisposable
    {
        private readonly AgentConfiguration _agentConfig;
        private readonly HttpClient _httpClient;
        public AgentDeviceCreation(AgentConfiguration agentConfiguration)
        {
            _agentConfig = agentConfiguration;

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_agentConfig.ConnectionStrings.apiConnection);
        }


        /// <summary>
        /// Main procedure where the user need to communicate with the agent in order to create a new device
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task CreateDeviceProcedure(int clientId)
        {
            bool isCreating = true;
            while (isCreating)
            {
                // Display the type of devices the user can install
                Console.WriteLine("Choose the type of device you want to install :");
                int index = 1;
                foreach (string type in _agentConfig.DeviceType)
                {
                    Console.WriteLine($"{index}. {type}");
                    index++;
                }
                string deviceChoice = Console.ReadLine();

                // Process the user choice
                int deviceIndex;
                if (int.TryParse(deviceChoice, out deviceIndex) && deviceIndex >= 1 && deviceIndex <= _agentConfig.DeviceType.Count)
                {
                    string chosenDevice = _agentConfig.DeviceType[deviceIndex - 1];
                    Console.WriteLine($"You have chosen to create a {chosenDevice}");
                    AgentInstallDeviceDTO deviceFromDatabase = await CreateSpecificDeviceInDatabase(clientId, chosenDevice);
                    if (deviceFromDatabase is not null)
                    {
                        Console.WriteLine($"The {deviceFromDatabase.DeviceType} was successfuly created");

                        // Get additionnal informations for the device like NAS or ServerBay (connection infos, protocol used...)
                        IDeviceConfiguration deviceConfig = CreateDeviceConfiguration(deviceFromDatabase);

                        // Create the real device (on the agent) which will be monitored
                        Device device = CreateDevice(deviceFromDatabase, deviceConfig);
                        if (device is not null)
                        {
                            try
                            {
                                // Get the first retrieval of monitored information
                                await RetrieveAllMonitoredElementFromTheFirstTime(device);
                                Console.WriteLine("Monitored data retrieved");

                                // Store the retrieved informations in a json file in order to create a snapshot of the device
                                CreateDeviceSnapShot(device);
                                isCreating = false;
                            }
                            catch (DeviceSnapshotNotExistingException ex)
                            {
                                Log.Error("{deviceType} {deviceName} was created but impossible to retrieve the snapshot. The file is missing : \n {errorStackTrace}", device.DeviceType, device.Name, ex.StackTrace);
                                Console.WriteLine("Impossible to retrieve the snapshot of the device. the file is missing. Check the 'DeviceSnapshotFiles' folder");
                            }
                            catch (Exception ex)
                            {
                                Log.Error("The agent as encounter an error during the retrieval of monitored informations from the new device : \n {errorStackTrace}", ex.StackTrace);
                                Console.WriteLine("The agent as encounter an error during the retrieval of monitored informations from the new device");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }


        /// <summary>
        /// Allow to create a device by asking the user some informations. If successful the device will be registered in the database
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        private async Task<AgentInstallDeviceDTO> CreateSpecificDeviceInDatabase(int clientId, string deviceType)
        {
            AgentInstallDeviceDTO device = new();
            device.ClientId = clientId;
            // Transform the Physical Server and Physical Computer to the same device type (PhysicalDevice) same for the Virtuals ones with VirtualDevice
            if (deviceType.Contains("Physical Server"))
            {
                device.DeviceType = "PhysicalDevice";
                device.ServerOrComputer = "Server";
            }
            else if (deviceType.Contains("Virtual Server"))
            {
                device.DeviceType = "VirtualDevice";
                device.ServerOrComputer = "Server";
            }
            else if (deviceType.Contains("Physical Computer"))
            {
                device.DeviceType = "PhysicalDevice";
                device.ServerOrComputer = "Computer";
            }
            else if (deviceType.Contains("Virtual Computer"))
            {
                device.DeviceType = "VirtualDevice";
                device.ServerOrComputer = "Computer";
            }

            switch (deviceType)
            {
                case "NAS":
                    device.DeviceType = "NAS";
                    device.Brand = ChooseNASBrand();
                    device.Model = ChooseNASModel(device.Brand);
                    break;
                case "Server Bay":
                    device.DeviceType = "ServerBay";
                    device.Brand = ChooseServerBayBrand();
                    device.Model = ChooseServerBayModel(device.Brand);
                    break;
                default:
                    // PhysicalDevice or VirtualDevice (Server just like computer)
                    device.OperatingSystem = ChooseOperatingSystem(deviceType);
                    device.Distribution = ChooseDistribution(device.OperatingSystem, deviceType);
                    break;
            }
            device.Name = ChooseDeviceName();
            
            // It's possible to link a VirtualDevice to a PhysicalDevice (Virtual Machines)
            if (deviceType.Contains("Virtual"))
            {
                Console.WriteLine("Do you want to assign this virtual device to an existing physical one ? (y/n)");
                string userInput = Console.ReadLine();
                if (userInput == "y")
                {
                    int deviceParentId = await AssignVirtualToPhysicalDevice(clientId, deviceType, device.Name);
                    if (deviceParentId != 0)
                    {
                        device.ParentDeviceId = deviceParentId;
                    }
                }
            }

            try
            {
                // Create the Device in database
                var deviceCreated = await _httpClient.PostAsJsonAsync("api/database/device/Create", device);
                if (deviceCreated.IsSuccessStatusCode) 
                {
                    AgentInstallDeviceDTO newCreatedDevice = await deviceCreated.Content.ReadFromJsonAsync<AgentInstallDeviceDTO>();
                    if (newCreatedDevice is not null)
                    {

                        return newCreatedDevice;
                    }
                }
                else
                {
                    Console.WriteLine("Device was created in database but impossible to retrieve it");
                }
            }
            catch (Exception ex)
            {
                Log.Warning("Impossible to create a {device} \n {stackTrace}", deviceType, ex.StackTrace);
            }

            return new AgentInstallDeviceDTO();
        }


        //------------------------NAS------------------------//
        private string ChooseNASBrand()
        {
            string brandChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible NAS brands
                int index = 1;
                Console.WriteLine("Choose a NAS brand between these choices :");
                foreach (NASAvailable nas in _agentConfig.ConfigurableDevice.NAS)
                {
                    Console.WriteLine($"{index}. {nas.Brand}");
                    index++;
                }
                string nasBrandChoice = Console.ReadLine();

                // Process the user choice
                int nasIndex;
                if (int.TryParse(nasBrandChoice, out nasIndex) && nasIndex >= 1 && nasIndex <= _agentConfig.ConfigurableDevice.NAS.Count)
                {
                    brandChoosed = _agentConfig.ConfigurableDevice.NAS.FirstOrDefault(nas => nas.Brand == (_agentConfig.ConfigurableDevice.NAS[nasIndex - 1].Brand)).Brand;
                    Console.WriteLine($"You have choose the brand : {brandChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return brandChoosed;
        }
        
        private string ChooseNASModel(string nasBrand)
        {
            NASAvailable nas = _agentConfig.ConfigurableDevice.NAS.FirstOrDefault(nas => nas.Brand == nasBrand);
            string modelChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible NAS models
                int index = 1;
                Console.WriteLine("Choose a NAS model between these choices :");
                foreach (string model in nas.Models)
                {
                    Console.WriteLine($"{index}. {model}");
                    index++;
                }
                string nasModelChoice = Console.ReadLine();

                // Porcess the user choice
                int nasIndex;
                if (int.TryParse(nasModelChoice, out nasIndex) && nasIndex >= 1 && nasIndex <= nas.Models.Count)
                {
                    modelChoosed = nas.Models[nasIndex - 1];
                    Console.WriteLine($"You have choose the model : {modelChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return modelChoosed;
        }


        //----------------------ServerBay----------------------//
        private string ChooseServerBayBrand()
        {
            string brandChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible server bays brands
                int index = 1;
                Console.WriteLine("Choose a ServerBay brand between these choices :");
                foreach (ServerBayAvailable serverBay in _agentConfig.ConfigurableDevice.ServerBay)
                {
                    Console.WriteLine($"{index}. {serverBay.Brand}");
                    index++;
                }
                string serverBayBrandChoice = Console.ReadLine();

                // Process the user choice
                int serverBayIndex;
                if (int.TryParse(serverBayBrandChoice, out serverBayIndex) && serverBayIndex >= 1 && serverBayIndex <= _agentConfig.ConfigurableDevice.NAS.Count)
                {
                    brandChoosed = _agentConfig.ConfigurableDevice.ServerBay.FirstOrDefault(nas => nas.Brand == (_agentConfig.ConfigurableDevice.ServerBay[serverBayIndex - 1].Brand)).Brand;
                    Console.WriteLine($"You have choose the brand : {brandChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return brandChoosed;
        }
        
        private string ChooseServerBayModel(string serverBayBrand)
        {
            ServerBayAvailable serverBay = _agentConfig.ConfigurableDevice.ServerBay.FirstOrDefault(serverBay => serverBay.Brand == serverBayBrand);
            string modelChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible server bays models
                int index = 1;
                Console.WriteLine("Choose a ServerBay model between these choices :");
                foreach (string model in serverBay.Models)
                {
                    Console.WriteLine($"{index}. {model}");
                    index++;
                }
                string serverBayModelChoice = Console.ReadLine();

                // Process the user choice
                int serverBayIndex;
                if (int.TryParse(serverBayModelChoice, out serverBayIndex) && serverBayIndex >= 1 && serverBayIndex <= serverBay.Models.Count)
                {
                    modelChoosed = serverBay.Models[serverBayIndex - 1];
                    Console.WriteLine($"You have choose the model : {modelChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return modelChoosed;
        }


        //-------------PhysicalAndVirtual Devices-------------//
        private string ChooseOperatingSystem(string deviceType)
        {
            string osChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible physical and virtual devices operating systems
                int index = 1;
                Console.WriteLine($"Choose a {deviceType} operating system between these choices :");
                foreach (ServerAndComputerAvailable serverAndComputer in _agentConfig.ConfigurableDevice.ServerAndComputer)
                {
                    Console.WriteLine($"{index}. {serverAndComputer.OperatingSystem}");
                    index++;
                }
                string serverAndComputerOSChoice = Console.ReadLine();

                // Process the user choice
                int serverAndComputerIndex;
                if (int.TryParse(serverAndComputerOSChoice, out serverAndComputerIndex) && serverAndComputerIndex >= 1 && serverAndComputerIndex <= _agentConfig.ConfigurableDevice.ServerAndComputer.Count)
                {
                    osChoosed = _agentConfig.ConfigurableDevice.ServerAndComputer.FirstOrDefault(sc => sc.OperatingSystem == (_agentConfig.ConfigurableDevice.ServerAndComputer[serverAndComputerIndex - 1].OperatingSystem)).OperatingSystem;
                    Console.WriteLine($"You have choose the brand : {osChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return osChoosed;
        }

        private string ChooseDistribution(string serverAndComputerOS, string deviceType)
        {
            ServerAndComputerAvailable serverAndComputer = _agentConfig.ConfigurableDevice.ServerAndComputer.FirstOrDefault(sc => sc.OperatingSystem == serverAndComputerOS);
            string distributionChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                // Display the possible physical and virtual devices distributions
                int index = 1;
                Console.WriteLine($"Choose a {deviceType} distribution between these choices :");
                foreach (string distribution in serverAndComputer.Distributions)
                {
                    Console.WriteLine($"{index}. {distribution}");
                    index++;
                }
                string serverAndComputerDistributionChoice = Console.ReadLine();

                // Process the user choice
                int serverAndComputerIndex;
                if (int.TryParse(serverAndComputerDistributionChoice, out serverAndComputerIndex) && serverAndComputerIndex >= 1 && serverAndComputerIndex <= serverAndComputer.Distributions.Count)
                {
                    distributionChoosed = serverAndComputer.Distributions[serverAndComputerIndex - 1];
                    Console.WriteLine($"You have choose the distribution : {distributionChoosed}");
                    validChoice = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            return distributionChoosed;
        }


        //--------------------Other methods-------------------//
        private string ChooseDeviceName()
        {
            string currentMachineName = Environment.MachineName;
            Console.WriteLine($"Enter the name of the device you want to install ({currentMachineName} -> press enter):");
            string deviceName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                // Get the default machine name if the user choose to press enter
                deviceName = currentMachineName;
                Console.WriteLine("Using the default device name: " + deviceName);
            }
            else
            {
                Console.WriteLine("Using the provided device name: " + deviceName);
            }
            return deviceName;
        }


        /// <summary>
        /// Virtual devices (server as computer) can be nested in physical devices in order to be correctly seen on the user interfaces.
        /// This method will assign a virtual device to a physical one.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="deviceType"></param>
        /// <param name="deviceName"></param>
        /// <returns></returns>
        private async Task<int> AssignVirtualToPhysicalDevice(int clientId, string deviceType, string deviceName)
        {
            var physicalDevices = await _httpClient.GetFromJsonAsync<List<AgentInstallDeviceDTO>>($"api/database/device/GetAllPhysicalbyClientAgentConfig/{clientId}");
            if (physicalDevices is not null)
            {
                bool validChoice = false;
                while (!validChoice)
                {
                    // Get if the devices to display are Server or Computer
                    string serverOrComputer = deviceType == "Virtual Server" ? "Server" : "Computer";
                    var devicesByType = physicalDevices.Where(d => d.ServerOrComputer == serverOrComputer).ToList();
                    Console.WriteLine($"Select the physical {serverOrComputer} that you want to link the new {deviceType}: (default machine name: \"{deviceName}\" -> press enter)");

                    // Display the differents devices
                    int index = 1;
                    foreach (AgentInstallDeviceDTO physicalDevice in devicesByType)
                    {
                        Console.WriteLine($"{index}. {physicalDevice.Name}");
                        index++;
                    }
                    Console.WriteLine($"I don't want to link this {deviceType} to a physical {serverOrComputer} (press x)");
                    string deviceChoice = Console.ReadLine();

                    // Process the user choice
                    int deviceIndex;
                    if (int.TryParse(deviceChoice, out deviceIndex) && deviceIndex >= 1 && deviceIndex <= devicesByType.Count())
                    {
                        AgentInstallDeviceDTO chosenDevice = devicesByType[deviceIndex - 1];
                        Console.WriteLine($"You have chosen to link the new {deviceType} '{deviceName}' to the {chosenDevice.DeviceType} '{chosenDevice.Name}' (y/n)");
                        string userInput = Console.ReadLine();
                        if (userInput == "y")
                        {
                            return chosenDevice.Id;
                        }
                    }
                    else if (deviceChoice.ToLower() == "x")
                    {
                        Console.WriteLine($"The new {deviceType} will not be linked to a physical {serverOrComputer}");
                        return 0;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please try again.");
                    }
                }
            }
            return 0;
        }


        /// <summary>
        /// Specific devices like NAS or ServerBay need more informations in order to be monitored (Like SNMP or HTTP credentials).
        /// This method communicate with the user in order to retrieve thoses informations which will be send to the device configuration.
        /// </summary>
        /// <param name="deviceDTO"></param>
        /// <returns></returns>
        /// <exception cref="DeviceConfigurationNotExistingException"></exception>
        private IDeviceConfiguration CreateDeviceConfiguration(AgentInstallDeviceDTO deviceDTO)
        {
            DevicesConfigurationService deviceConfigurationService = new();

            IDeviceConfiguration deviceConfig = deviceConfigurationService.CreateDeviceConfiguration(deviceDTO);
            if ((deviceDTO.DeviceType == "NAS" || deviceDTO.DeviceType == "ServerBay") && deviceConfig is null)
            {
                throw new DeviceConfigurationNotExistingException($"No configuration found for the {deviceDTO.DeviceType} {deviceDTO.Brand} {deviceDTO.Model} named {deviceDTO.Name}");
            }
            Console.WriteLine("Device configuration was correctly done");

            return deviceConfig;
        }


        /// <summary>
        /// Create the device to be monitored with it's own configuration
        /// </summary>
        /// <param name="deviceDTO"></param>
        /// <param name="deviceConfig"></param>
        /// <returns></returns>
        private Device CreateDevice(AgentInstallDeviceDTO deviceDTO, IDeviceConfiguration deviceConfig)
        {
            DeviceFactory deviceFactory = new(_agentConfig);
            try
            {
                Device newDevice = deviceFactory.CreateDevice(deviceDTO, deviceConfig);
                if (newDevice is not null)
                    return newDevice;
            }
            catch (Exception ex) when (ex is DeviceNotExistingException || ex is DeviceUnknownException)
            {
                Log.Error(ex.Message);
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error("The agent as encounter an error when creating a new device : \n {errorStackTrace}", ex.StackTrace);
                Console.WriteLine("The agent as encounter an error when creating a new device");
            }
            return null;
        }


        /// <summary>
        /// Get the first retrieval of monitored information in order to be stored within the Device Object
        /// </summary>
        /// <param name="device"></param>
        /// <returns></returns>
        private async Task<Device> RetrieveAllMonitoredElementFromTheFirstTime(Device device)
        {
            Console.WriteLine("Retrieving all monitored informations (please wait)...");
            await device.SetSnapShotMonitoredInformations();
            await device.AssignDeviceIdAndNameToEachNeededDeviceItems();

            return device;
        }


        /// <summary>
        /// In order to retrieve the state of the device when it was shut down we need to store a snapshot of it in a configuration file.
        /// This method create a snapshot of the device and store it in a configuration file
        /// </summary>
        /// <param name="deviceDTO"></param>
        /// <param name="deviceConfig"></param>
        private void CreateDeviceSnapShot(Device device)
        {
            Console.WriteLine("Creating the snapshot of the device (please wait)...");

            var jsonOption = new JsonSerializerSettings { Formatting = Formatting.Indented };
            string filePath = Directory.GetCurrentDirectory() + $"\\DevicesSnapshotFiles\\{device.DeviceType}_{device.Name}_snapshot.json";
            File.WriteAllText(filePath, JsonConvert.SerializeObject(device, jsonOption));

            if (!File.Exists(filePath))
            {
                throw new DeviceSnapshotNotExistingException("No snapshot file found in the directory");
            }
            Console.WriteLine("Device snapshot created successfuly");
        }




        public void Dispose()
        {
            _httpClient.Dispose();
        }

    }
}
