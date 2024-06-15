using Microsoft.AspNetCore.SignalR;

namespace WATCHER192.Server.Hubs
{
    public class AgentHub : Hub
    {
        public AgentHub()
        {
            
        }

        public async Task SendMessage(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message + " and the server");
        }



    }
}
