using Microsoft.AspNetCore.SignalR;
using WATCHER192.Shared.DTOs.DeviceDTOs;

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


        public async Task SendMonitoredDevicesToClient(List<DeviceDTO> devices)
        {
            await Clients.All.SendAsync("SendMonitoredDevicesToClient", devices);
        }

    }
}
