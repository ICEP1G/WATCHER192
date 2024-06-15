using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.Notifications;

namespace WATCHER192.Agent.StateContainers
{
    /// <summary>
    /// Store the temporary notifications in order to send it in one row
    /// </summary>
    public static class NotificationStateContainer
    {
        public static List<NotificationDto> NotificationsList { get; set; } = new();
    }
}
