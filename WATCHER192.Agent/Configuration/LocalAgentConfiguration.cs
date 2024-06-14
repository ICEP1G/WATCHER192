using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Configuration
{

    public class LocalAgentConfiguration
    {
        public bool IsAlreadyInstalled { get; set; }
        public int StartWaitingTime { get; set; }
        public int RetrievalInfosInterval { get; set; }
    }
}
