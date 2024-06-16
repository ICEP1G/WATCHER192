using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.NotificationDTOs;

namespace WATCHER192.Agent.StateContainers
{
    /// <summary>
    /// Store the temporary notifications in order to send them in one row
    /// </summary>
    public static class NotificationStateContainer
    {
        public static List<CreateNotificationDTO> NotificationsList { get; set; } = new();
    }
}
