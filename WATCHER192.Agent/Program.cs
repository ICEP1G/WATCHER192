// See https://aka.ms/new-console-template for more information

using System.Management;
using System.Text;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.NAS;
using WATCHER192.Agent.Devices.ServerBay_Devices;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

Console.WriteLine("Welcome to Watcher.192");

WindowsRelated_StrategyService windowsRelated_StrategyService = new WindowsRelated_StrategyService();



ServerBay_DELL serverBay_DELL = new("DELL_server", "ServerBay", "DELL", "iDRAC");
ServerBay_DELL serverBay_DELL2 = new("DELL_server2", "ServerBay", "DELL", "iDRAC");
List<ServerBay> serverBayList = new() { serverBay_DELL, serverBay_DELL2 };
PhysicalDevice physicalDevice = new("PhysicalDevice_Test", "PhysicalServer", "Windows", "10", windowsRelated_StrategyService, serverBayList, true);

foreach (var item in physicalDevice.LinkableServerBays)
{
    Console.WriteLine(item.Name + " " + item.Model + " " + item.Brand + " " + item.Model);
    await item.GetHardDrivesInfoAsync();
    foreach (var drive in item.HardDrives)
    {
        Console.WriteLine(drive.Number + " " + drive.Size + " " + drive.Status);
    }
}

await physicalDevice.GetHardDrivesInfo();
foreach (var drive in physicalDevice.HardDrives)
{
    Console.WriteLine(drive.Number + " " + drive.Size + " " + drive.Status);
}


//PhysicalDevice physicalDevice1 = new("Srv-rdpm", "PhysicalServer", "Windows", "10", windowsRelated_StrategyService);
//Console.WriteLine(physicalDevice1.GetDiskPartitionsInfo());
//Console.WriteLine(physicalDevice1.GetHardDrivesInfo());


Status_NotificationConfiguration OK_hardDriveStateNotification = new()
{
    EnableApplicationNotification = true,
    EnablePushNotification = true,
    EnableEmailNotification = false,
    NotificationType = "Warning",
    Status = "OK"
};

Status_NotificationConfiguration ERROR_hardDrivStateNotification = new()
{
    EnableApplicationNotification = true,
    EnablePushNotification = true,
    EnableEmailNotification = true,
    NotificationType = "Error",
    Status = "Predictive Failure"
};


HardDrive hardDrive = new(0, 465.76f, "OK")
{
    Model = "CT500MX500SSD1",
    SerialNumber = "1907E1E9EE33",
    NotificationConfigurations = new()
    {
        OK_hardDriveStateNotification,
        ERROR_hardDrivStateNotification
    }
};





var statusNotifications = hardDrive.NotificationConfigurations.OfType<Status_NotificationConfiguration>();
foreach (var stateNotif in statusNotifications)
{
    Console.WriteLine(stateNotif.Status);
}

foreach (var notification in hardDrive.NotificationConfigurations)
{
    if (notification is Status_NotificationConfiguration StateNotification)
    {
        Console.WriteLine(StateNotification.Status);
    }
}

var ooo = windowsRelated_StrategyService.GetUsersInfo();








//foreach (OSUpdate update in windowsRelated_StrategyService.GetUpdatesInfo())
//{
//    if (update is WindowsUpdate windowsUpdate)
//    {
//        Console.WriteLine(windowsUpdate.Title);
//    }

//}




