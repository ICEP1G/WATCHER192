// See https://aka.ms/new-console-template for more information

using Lextm.SharpSnmpLib;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Management;
using System.Text;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.NAS;
using WATCHER192.Agent.Devices.ServerBay_Devices;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.Notifications.NotificationConfigurations;
using WUApiLib;


var services = new ServiceCollection();
// services.AddWhatYouWant
//services.AddOptions<DeviceConfiguration>().BindConfiguration("devicesconfiguration");
var serviceProvider = services.BuildServiceProvider();

var builder = new ConfigurationBuilder();
builder.AddJsonFile("appsettings.json", false, reloadOnChange: true);
builder.AddJsonFile("devicesconfigurations.json", false, reloadOnChange: true);
var configuration = builder.Build();


Console.WriteLine("Welcome to Watcher.192");






WindowsRelated_StrategyService windowsRelated_StrategyService = new WindowsRelated_StrategyService();

SnmpHelper snmpHelper = new SnmpHelper();






//ServerBay_DELL serverBay_DELL = new("DELL_server", "ServerBay", "DELL", "iDRAC");
//ServerBay_DELL serverBay_DELL2 = new("DELL_server2", "ServerBay", "DELL", "iDRAC");
//List<ServerBay> serverBayList = new() { serverBay_DELL, serverBay_DELL2 };
//PhysicalDevice physicalDevice = new("PhysicalDevice_Test", "PhysicalServer", "Windows", "10", windowsRelated_StrategyService, serverBayList, true);

//foreach (var item in physicalDevice.LinkableServerBays)
//{
//    Console.WriteLine(item.Name + " " + item.Model + " " + item.Brand + " " + item.Model);
//    await item.GetHardDrivesInfoAsync();
//    foreach (var drive in item.HardDrives)
//    {
//        Console.WriteLine(drive.IndexNumber + " " + drive.Size + " " + drive.HealthStatus);
//    }
//}

//await physicalDevice.GetHardDrivesInfo();
//foreach (var drive in physicalDevice.HardDrives)
//{
//    Console.WriteLine(drive.IndexNumber + " " + drive.Size + " " + drive.HealthStatus);
//}


//PhysicalDevice physicalDevice1 = new("Srv-rdpm", "PhysicalServer", "Windows", "10", windowsRelated_StrategyService);
//Console.WriteLine(physicalDevice1.GetDiskPartitionsInfo());
//Console.WriteLine(physicalDevice1.GetHardDrivesInfo());


HealthStatus_NotificationConfiguration OK_hardDriveStateNotification = new()
{
    EnableApplicationNotification = true,
    EnablePushNotification = true,
    EnableEmailNotification = false,
    NotificationType = "Warning",
    HealthStatus = "OK"
};

HealthStatus_NotificationConfiguration ERROR_hardDrivStateNotification = new()
{
    EnableApplicationNotification = true,
    EnablePushNotification = true,
    EnableEmailNotification = true,
    NotificationType = "Error",
    HealthStatus = "Predictive Failure"
};


HardDrive hardDrive = new()
{
    IndexNumber = 0,
    Size = 465.76f,
    HealthStatus = "OK",
    Model = "CT500MX500SSD1",
    SerialNumber = "1907E1E9EE33",
    NotificationConfigurations = new()
    {
        OK_hardDriveStateNotification,
        ERROR_hardDrivStateNotification
    }
};





var statusNotifications = hardDrive.NotificationConfigurations.OfType<HealthStatus_NotificationConfiguration>();
foreach (var stateNotif in statusNotifications)
{
    Console.WriteLine(stateNotif.HealthStatus);
}

foreach (var notification in hardDrive.NotificationConfigurations)
{
    if (notification is HealthStatus_NotificationConfiguration StateNotification)
    {
        Console.WriteLine(StateNotification.HealthStatus);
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




