using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Agent.Agent;
using WATCHER192.Agent.Configuration;

namespace WATCHER192.Agent.Agent
{
    public class AgentDeviceConfiguration
    {
        private readonly AgentConfiguration _agentConfig;
        private readonly HttpClient _httpClient;
        public AgentDeviceConfiguration(AgentConfiguration agentConfiguration)
        {
            _agentConfig = agentConfiguration;

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_agentConfig.ConnectionStrings.apiConnection);
        }


        /// <summary>
        /// Main procedure where the user need to communicate with the agent in choose if he want to add a client or a device
        /// </summary>
        /// <returns></returns>
        public async Task StartDeviceInstallationProcess()
        {
            Console.WriteLine("Installation process launched.................................");
            bool shouldRetry = true;
            while (shouldRetry)
            {
                try
                {
                    HttpResponseMessage clientResponse = await _httpClient.GetAsync("api/client/getall");
                    if (clientResponse.IsSuccessStatusCode)
                    {
                        // Check if there is at least one client in the database
                        List<AgentInstallClientDTO> clients = await clientResponse.Content.ReadFromJsonAsync<List<AgentInstallClientDTO>>();
                        if (clients.Count > 0)
                        {
                            // Display the list of client to choose
                            Console.WriteLine("Clients found in the database:");
                            int index = 0;
                            foreach (var client in clients)
                            {
                                Console.WriteLine($"{index + 1}. {client.Name}");
                                index++;
                            }

                            Console.WriteLine("Add a new client (press a)");
                            bool validChoice = false;
                            while (!validChoice)
                            {
                                Console.WriteLine("Please choose a client or add a new one:");
                                string choice = Console.ReadLine();

                                int clientIndex;
                                if (int.TryParse(choice, out clientIndex) && clientIndex >= 1 && clientIndex <= clients.Count)
                                {
                                    AgentInstallClientDTO clientChoosed = clients.FirstOrDefault(c => c.Name == (clients[clientIndex - 1].Name));
                                    Console.WriteLine($"You have choose the client : {clientChoosed.Name}");

                                    // Create a device for the selected client
                                    bool addNewDevice = true;
                                    while (addNewDevice)
                                    {
                                        using (var agentDeviceCreation = new AgentDeviceCreation(_agentConfig))
                                        {
                                            await agentDeviceCreation.CreateDeviceProcedure(clientChoosed.Id);
                                        }

                                        Console.WriteLine("Do you want to add another device ? (y/n)");
                                        string userInput = Console.ReadLine();
                                        addNewDevice = userInput == "y" ? true : false;
                                    }
                                    validChoice = true;
                                }
                                else if (choice.ToLower() == "a")
                                {
                                    // Create a new client if user wanted to
                                    bool clientCreated = await CreateNewClient();
                                    Console.WriteLine(clientCreated is true ? "New client created successfully." : "Failed to create new client.");
                                    validChoice = true;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice. Please try again.");
                                }
                            }
                        }
                        else
                        {
                            // Create a new client if no one is found in the database
                            Console.WriteLine("No clients found in the database.");
                            bool clientCreated = await CreateNewClient();
                            Console.WriteLine(clientCreated is true ? "New client created successfully." : "Failed to create new client.");
                        }

                        Console.WriteLine("Do you want to add a new device or a new client ? (y/n)");
                        string userClientInput = Console.ReadLine();
                        shouldRetry = userClientInput == "y" ? true : false;
                    }
                    else
                    {
                        Console.WriteLine($"Request failed with status code {clientResponse.StatusCode}. Do you want to retry? (y/n)");
                        string userInput = Console.ReadLine();
                        shouldRetry = userInput == "y" ? true : false;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("An error occurred during the installation process : \n {errorStackTrace}", ex.StackTrace);
                    Console.WriteLine("An error occurred during the installation process. Press 'y' to retry or any other key to stop the installation process.");
                    ConsoleKeyInfo userInput = Console.ReadKey();
                    shouldRetry = userInput.KeyChar == 'y';
                }

            }

        }


        /// <summary>
        /// Create the client in the database
        /// </summary>
        /// <returns></returns>
        private async Task<bool> CreateNewClient()
        {
            Console.WriteLine("Enter the name of the new client :");
            string clientName = Console.ReadLine();
            var response = await _httpClient.PostAsJsonAsync("api/client/Create", clientName);

            return response.IsSuccessStatusCode;
        }



        public void StartDeviceConfigurationProcess()
        {
        }


    }
}
