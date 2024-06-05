using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Agent
{
    public static class AgentDevicesOrchestrator
    {
        private static IOptionsMonitor<AgentConfiguration> _optionsAgentConfig;

        public static void StartDevicesOrchestrator()
        {
            // Get the configuration from the static IOptionsMonitor object
            //AgentConfiguration agentConfig = _optionsAgentConfig.CurrentValue;


        }

    }
}
