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

        public async Task StartDeviceInstallationProcess()
        {
            bool shouldRetry = true;
            while (shouldRetry)
            {
                try
                {
                    Console.WriteLine("Installation process launched.................................");
                    HttpResponseMessage clientResponse = await _httpClient.GetAsync("api/client/getall");
                    if (clientResponse.IsSuccessStatusCode)
                    {
                        List<AgentInstallClientDTO> clients = await clientResponse.Content.ReadFromJsonAsync<List<AgentInstallClientDTO>>();
                        if (clients.Count > 0)
                        {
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

                                    using(var agentDeviceCreation = new AgentDeviceCreation(_agentConfig))
                                    {
                                        await agentDeviceCreation.CreateNewDevice(clientChoosed.Id);
                                    }

                                    
                                    validChoice = true;
                                }
                                else if (choice.ToLower() == "a")
                                {
                                    bool clientCreated = await CreateNewClient();
                                    if (clientCreated)
                                        Console.WriteLine("New client created successfully.");
                                    else
                                        Console.WriteLine("Failed to create new client.");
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
                            Console.WriteLine("No clients found in the database.");
                            bool clientCreated = await CreateNewClient();
                            if (clientCreated)
                                Console.WriteLine("New client created successfully.");
                            else
                                Console.WriteLine("Failed to create new client.");
                        }
                        shouldRetry = false;
                    }
                    else
                    {
                        Console.WriteLine($"Request failed with status code {clientResponse.StatusCode}. Do you want to retry? (y/n)");
                        ConsoleKeyInfo userInput = Console.ReadKey();
                        shouldRetry = userInput.KeyChar == 'y';
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred during the installation process");
                    Console.WriteLine("An error occurred during the installation process. Press 'y' to retry or any other key to stop the installation process.");
                    ConsoleKeyInfo userInput = Console.ReadKey();
                    shouldRetry = userInput.KeyChar == 'y';
                }
            }
        }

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
