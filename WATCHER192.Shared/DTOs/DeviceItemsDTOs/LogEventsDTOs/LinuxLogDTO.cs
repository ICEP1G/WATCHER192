
namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    public class LinuxLogDTO : OSLogDTO
    {

        public override string OSType { get; init; } = "Linux";
    }
}
