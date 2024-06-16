using Microsoft.AspNetCore.SignalR;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Server.Hubs
{
    public class WatcherHub : Hub
    {
        public WatcherHub()
        {
            
        }

        public async Task SendMessage(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message + " and the server");
        }


        /// <summary>
        /// This method is used as a bridge to send the monitored devices from the agent app to the client apps
        /// </summary>
        /// <param name="devicesDTO"></param>
        /// <returns></returns>
        public async Task SendMonitoredDevicesToAPI(List<string> devicesDTO)
        {
            await Clients.All.SendAsync("SendMonitoredDevicesToClient", devicesDTO);
        }


    }
}
