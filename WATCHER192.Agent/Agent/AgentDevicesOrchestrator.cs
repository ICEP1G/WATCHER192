using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Configuration;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Exceptions;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.Mapper;
using WATCHER192.Agent.StateContainers;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.DTOs.NotificationDTOs;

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
            _httpClient.BaseAddress = new Uri(_agentConfig.ConnectionStrings.apiConnection);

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

            // Apply the main task to update all monitored devices on this agent
            List<Task> taskList = new();
            foreach (Device device in _deviceSnapshots.DeviceSnapshotList)
            {
                taskList.Add(Task.Run(() => { device.SetAllMonitoredInformations(); }));
            }

            try
            {
                await Task.WhenAll(taskList);

                // Map the devices to their dtos equivalent and send it by SignalR to the API (We're using List<string> because it's impossible to send the whole object)
                List<DeviceDTO> deviceDTOs = DeviceMapper.MapDevicesToDeviceDTOs(_deviceSnapshots.DeviceSnapshotList);
                SendNewlyMonitoredInformations(hubConnection, deviceDTOs);

                if (NotificationStateContainer.NotificationsList.Count > 0)
                {
                    await SendNewlyDetectedNotifications();
                }

                _deviceSnapshots.DeviceSnapshotList.ForEach(ds => DeviceHelper.OverrideDeviceSnapshot(ds));
            }
            catch (DeviceMappingException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error("An error occured during the monitoring of a device : \n {errorStackTrace}", ex.Message);
            }
            
        }


        /// <summary>
        /// Allow to serialize all monitored devices and send it to the API by SignalR
        /// </summary>
        /// <param name="hubConnection"></param>
        public void SendNewlyMonitoredInformations(HubConnection hubConnection, List<DeviceDTO> deviceDTOs)
        {
            List<string> jsonDevicesDTO = new();
            foreach (DeviceDTO deviceDTO in deviceDTOs)
            {
                string jsonDeviceDTO = JsonConvert.SerializeObject(deviceDTO);
                jsonDevicesDTO.Add(jsonDeviceDTO);
            }
            hubConnection?.InvokeAsync("SendMonitoredDevicesToAPI", jsonDevicesDTO);
        }


        /// <summary>
        /// Allow to send the notifications detected from the last monitored routine
        /// </summary>
        /// <returns></returns>
        public async Task SendNewlyDetectedNotifications()
        {
            List<CreateNotificationDTO> notificationDTOs = NotificationStateContainer.NotificationsList;
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/notification/create", notificationDTOs);
                if (response.IsSuccessStatusCode)
                    NotificationStateContainer.NotificationsList.Clear();
                else
                    Console.WriteLine("At least one notification wasn't registered");
            }
            catch (Exception ex)
            {
                Log.Warning("At least one notification wasn't registered \n {stackTrace}", ex.StackTrace);
            }
        }



        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

    }
}
