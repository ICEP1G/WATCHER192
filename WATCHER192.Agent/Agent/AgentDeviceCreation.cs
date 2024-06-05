using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.AgentConfiguration;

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


        public async Task CreateNewDevice(int clientId)
        {

            bool validChoice = false;
            while (!validChoice)
            {
                Console.WriteLine("Choose the type of device you want to install :");
                int index = 1;
                foreach (string type in _agentConfig.DeviceType)
                {
                    Console.WriteLine($"{index}. {type}");
                    index++;
                }
                string deviceChoice = Console.ReadLine();
                int deviceIndex;
                if (int.TryParse(deviceChoice, out deviceIndex) && deviceIndex >= 1 && deviceIndex <= _agentConfig.DeviceType.Count)
                {
                    string chosenDevice = _agentConfig.DeviceType[deviceIndex - 1];
                    Console.WriteLine($"You have chosen to create a {chosenDevice}");

                    await CreateSpecificDevice(chosenDevice);


                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }


        private async Task CreateSpecificDevice(string deviceType)
        {
            AgentInstallDeviceDTO device = new();
            switch (deviceType)
            {
                case "NAS":
                    string nasBrand = ChooseNASBrand();
                    string nasModel = ChooseNASModel(nasBrand);
                    break;
                case "Server bay":
                    string serverBayBrand = ChooseServerBayBrand();
                    string serverBayModel = ChooseServerBayModel(serverBayBrand);
                    break;
                default: 
                    // PhysicalDevice or VirtualDevice (Server just like computer)
                    string serverOrComputerOS = ChooseOperatingSystem(deviceType);
                    string serverOrComputerDistribution = ChooseDistribution(serverOrComputerOS, deviceType);
                    break;
            }
            Console.WriteLine("Enter the name of the new device :");
            string deviceName = Console.ReadLine();


            var response = await _httpClient.PostAsJsonAsync("api/device/Create", deviceName);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("New device created successfully.");
            }
            else
            {
                Console.WriteLine("Failed to create the device.");
            }

        }


        //------------------------NAS------------------------//
        private string ChooseNASBrand()
        {
            string brandChoosed = string.Empty;
            bool validChoice = false;
            while (!validChoice)
            {
                int index = 1;
                Console.WriteLine("Choose a NAS brand between these choices :");
                foreach (NASAvailable nas in _agentConfig.ConfigurableDevice.NAS)
                {
                    Console.WriteLine($"{index}. {nas.Brand}");
                    index++;
                }
                string nasBrandChoice = Console.ReadLine();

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
                int index = 1;
                Console.WriteLine("Choose a NAS model between these choices :");
                foreach (string model in nas.Models)
                {
                    Console.WriteLine($"{index}. {model}");
                    index++;
                }
                string nasModelChoice = Console.ReadLine();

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
                int index = 1;
                Console.WriteLine("Choose a ServerBay brand between these choices :");
                foreach (ServerBayAvailable serverBay in _agentConfig.ConfigurableDevice.ServerBay)
                {
                    Console.WriteLine($"{index}. {serverBay.Brand}");
                    index++;
                }
                string serverBayBrandChoice = Console.ReadLine();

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
                int index = 1;
                Console.WriteLine("Choose a ServerBay model between these choices :");
                foreach (string model in serverBay.Models)
                {
                    Console.WriteLine($"{index}. {model}");
                    index++;
                }
                string serverBayModelChoice = Console.ReadLine();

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
                int index = 1;
                Console.WriteLine($"Choose a {deviceType} operating system between these choices :");
                foreach (ServerAndComputerAvailable serverAndComputer in _agentConfig.ConfigurableDevice.ServerAndComputer)
                {
                    Console.WriteLine($"{index}. {serverAndComputer.OperatingSystem}");
                    index++;
                }
                string serverAndComputerOSChoice = Console.ReadLine();

                int serverAndComputerIndex;
                if (int.TryParse(serverAndComputerOSChoice, out serverAndComputerIndex) && serverAndComputerIndex >= 1 && serverAndComputerIndex <= _agentConfig.ConfigurableDevice.NAS.Count)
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
                int index = 1;
                Console.WriteLine($"Choose a {deviceType} distribution between these choices :");
                foreach (string distribution in serverAndComputer.Distributions)
                {
                    Console.WriteLine($"{index}. {distribution}");
                    index++;
                }
                string serverBayModelChoice = Console.ReadLine();

                int serverAndComputerIndex;
                if (int.TryParse(serverBayModelChoice, out serverAndComputerIndex) && serverAndComputerIndex >= 1 && serverAndComputerIndex <= serverAndComputer.Distributions.Count)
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




        public void Dispose()
        {
            _httpClient.Dispose();
        }

    }
}
