using Microsoft.AspNetCore.SignalR;

namespace WATCHER192.Server.Hubs
{
    /// <summary>
    /// Allow to use a WebSocket connection in order to communicate with the AGENT and the CLIENTs
    /// </summary>
    public class WatcherHub : Hub
    {
        public WatcherHub()
        {
            
        }

        public async Task SendMessage(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", DateTime.Now.ToString() +  " | API is online");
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
