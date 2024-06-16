
namespace WATCHER192.Shared.Exceptions
{
    public class DeviceNotExistingException : Exception
    {
        public DeviceNotExistingException() { }

        public DeviceNotExistingException(string message) : base(message) 
        {

        }
    }
}
