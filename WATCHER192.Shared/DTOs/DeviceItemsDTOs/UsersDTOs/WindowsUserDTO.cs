
namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs
{
    public class WindowsUserDTO : OSUserDTO
    {
        public override string OSType { get; init; } = "Windows";
        public string Name { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsDisabled { get; set; }
        public List<string> UserGroups { get; set; }
    }
}
