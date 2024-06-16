
namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs
{
    public class LinuxUserDTO : OSUserDTO
    {
        public override string OSType { get; init; } = "Linux";
    }
}
