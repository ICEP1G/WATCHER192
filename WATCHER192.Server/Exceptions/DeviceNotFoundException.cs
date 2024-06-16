namespace WATCHER192.Server.Exceptions
{
    public class DeviceNotFoundException : Exception
    {
        public DeviceNotFoundException() { }

        public DeviceNotFoundException(string message) : base(message)
        {

        }
    }
}
