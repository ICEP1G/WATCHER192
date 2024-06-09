using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Agent
{
    public class AgentDevicesOrchestrator
    {
        private readonly AgentConfiguration _agentConfig;
        public AgentDevicesOrchestrator(AgentConfiguration optionsAgentConfig)
        {
            _agentConfig = optionsAgentConfig;
        }

        public async Task StartDevicesOrchestrator()
        {
            // Create a signalR connection to communicate with the API
            var hubConnection = new HubConnectionBuilder()
                .WithUrl(_agentConfig.ConnectionStrings.apiConnection + "agentHub")
                .Build();

            hubConnection.On<string>("ReceiveMessage", (message) =>
            {
                Console.WriteLine(message);
            });

            await hubConnection.StartAsync();
            await hubConnection.InvokeAsync("SendMessage", "Hello from the console application!");




        }

    }
}
