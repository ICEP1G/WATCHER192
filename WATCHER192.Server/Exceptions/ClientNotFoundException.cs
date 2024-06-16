namespace WATCHER192.Server.Exceptions
{
    public class ClientNotFoundException : Exception
    {
        public ClientNotFoundException() { }

        public ClientNotFoundException(string message) : base(message)
        {

        }
    }
}
