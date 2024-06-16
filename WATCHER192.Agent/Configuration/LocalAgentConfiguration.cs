
namespace WATCHER192.Agent.Configuration
{

    /// <summary>
    /// Represent the local configuration from the agent
    /// </summary>
    public class LocalAgentConfiguration
    {
        public bool IsAlreadyInstalled { get; set; }
        public int StartWaitingTime { get; set; }
        public int RetrievalInfosInterval { get; set; }
    }
}
