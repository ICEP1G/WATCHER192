using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Configuration;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.StateContainers;

namespace WATCHER192.Agent.Agent
{
    public class AgentDevicesOrchestrator : IHostedService
    {
        private readonly AgentConfiguration _agentConfig;
        private readonly LocalAgentConfiguration _localAgentConfig;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly DevicesSnapshots _deviceSnapshots;
        private readonly HttpClient _httpClient;

        private readonly PeriodicTimer _periodicTimer;

        public AgentDevicesOrchestrator(AgentConfiguration optionsAgentConfig, LocalAgentConfiguration localAgentConfig, IServiceScopeFactory serviceScopeFactory, DevicesSnapshots deviceSnapshots)
        {
            _agentConfig = optionsAgentConfig;
            _localAgentConfig = localAgentConfig;
            _serviceScopeFactory = serviceScopeFactory;
            _httpClient = new HttpClient();

            //_periodicTimer = new(TimeSpan.FromSeconds(_localAgentConfig.retrievalInfosInterval));
            _periodicTimer = new(TimeSpan.FromSeconds(10));
            _deviceSnapshots = deviceSnapshots;
        }


        /// <summary>
        /// Start a periodic task every 15sec (default) to monitore all devices registered in the agent
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                // Create a signalR connection to communicate with the API
                var hubConnection = new HubConnectionBuilder()
                   .WithUrl(_agentConfig.ConnectionStrings.apiConnection + "watcherHub")
                   .Build();

                hubConnection.On<string>("ReceiveMessage", (message) =>
                {
                    Console.WriteLine(message);
                });
                await hubConnection.StartAsync();


                while (await _periodicTimer.WaitForNextTickAsync(cancellationToken) && !cancellationToken.IsCancellationRequested)
                {
                    await StartDevicesOrchestrator(hubConnection);
                }

            }
            catch (Exception ex)
            {
                Log.Fatal("Impossible to execute the devices monitoring task : \n {errorStackTrace}", ex.StackTrace);
                Console.WriteLine("Impossible to execute the devices monitoring task");
                throw;
            }
        }


        /// <summary>
        /// Start the monitoring of each installed device on this agent
        /// </summary>
        /// <param name="hubConnection"></param>
        /// <returns></returns>
        public async Task StartDevicesOrchestrator(HubConnection hubConnection)
        {
            Console.WriteLine(DateTime.Now.ToString() + " | start sending the message");
            hubConnection?.InvokeAsync("SendMessage", "Hello from the console application ! " + DateTime.Now.ToString());
            Console.WriteLine(DateTime.Now.ToString() + " | message was send end");


            List<Task> taskList = new();
            foreach (Device device in _deviceSnapshots.DeviceSnapshotList)
            {
                taskList.Add(Task.Run(() => { device.SetAllMonitoredInformations(); }));
            }

            try
            {
                await Task.WhenAll(taskList);

                //hubConnection?.InvokeAsync("SendMonitoredDevicesToClient", _deviceSnapshots.DeviceSnapshotList);

                if (NotificationStateContainer.NotificationsList.Count > 0)
                {
                    foreach (var notif in NotificationStateContainer.NotificationsList)
                    {
                        Console.WriteLine(notif.DetectionDateOnAgent.ToString() + " | Title: " + notif.Title + "\nMessage: " + notif.Message);
                    }
                }
                NotificationStateContainer.NotificationsList.Clear();
                _deviceSnapshots.DeviceSnapshotList.ForEach(ds => DeviceHelper.OverrideDeviceSnapshot(ds));
            }
            catch (Exception ex)
            {
                Log.Error("An error occured during the monitoring of a device : \n {errorStackTrace}", ex.Message);
                Console.WriteLine($"An error occured during the monitoring of a device");
                //Log.Error("An error occured during the monitoring of the {deviceType} {deviceName} : \n {errorStackTrace}", device.DeviceType, device.Name, ex.Message);
                //Console.WriteLine($"An error occured during the monitoring of the {device.DeviceType} {device.Name}");
            }
            
        }




        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

    }
}
