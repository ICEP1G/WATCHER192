// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Configuration;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using WATCHER192.Agent;
using WATCHER192.Agent.Agent;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.Notifications.NotificationConfigurations;
using WATCHER192.Shared.Services;
using Timer = System.Timers.Timer;

namespace WATCHER192.Agent // Note: actual namespace depends on the project name.
{
    public class Program
    {
        /// <summary>
        /// Change the agent configuration file when the configuration is updated
        /// </summary>
        /// <param name="agentConfig"></param>
        /// <returns></returns>
        public static IConfigurationRoot ChangeAgentConfigurationFile(AgentConfiguration agentConfig)
        {
            // Write the new value in the config file
            var jsonOption = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText("appsettings.json", JsonSerializer.Serialize(agentConfig, jsonOption));

            // Create the new configuration
            var configBuilder = new ConfigurationBuilder();
            configBuilder.AddJsonFile("appsettings.json", false);
            var newConfiguration = configBuilder.Build();

            return newConfiguration;
        }

        static void Main(string[] args)
        {
            //------------Configuration process-------------//
            var services = new ServiceCollection();
            var builder = new ConfigurationBuilder();
            builder.AddJsonFile("appsettings.json", false);
                //.AddJsonFile("ConfigurationFiles\\agentconfiguration.json", false);
            var configuration = builder.Build();

            // Add needed services
            services.AddSingleton<IConfiguration>(configuration);

            // Bind all configuration file to their class equivalent
            services.AddOptions<AgentConfiguration>().Bind(configuration.GetSection("AgentConfiguration"));
            ServiceProvider serviceProvider = services.BuildServiceProvider();
            AgentConfiguration agentConfig = serviceProvider.GetRequiredService<IOptionsMonitor<AgentConfiguration>>().CurrentValue;

            // Create the Logger using the configuration JSON file
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();



            //------------Start the application------------//
            Log.Information("WATCHER192 launch procedure was started");
            Console.WriteLine("Welcome to WATCHER.192");
            try
            {

                agentConfig.StartWaitingTime = 12;
                configuration = ChangeAgentConfigurationFile(agentConfig);


                if (agentConfig.IsAlreadyInstalled is false)
                {
                    AgentDeviceConfiguration.StartDeviceInstallationProcess();
                }

                Console.WriteLine($"The agent will start after {agentConfig.StartWaitingTime} seconds if no input is detected.");
                Console.WriteLine("..............................................................");
                Console.WriteLine("Please press any key if you want to configure the agent.......");

                Timer timer = new Timer(agentConfig.StartWaitingTime * 1000);
                ManualResetEvent timerEvent = new(false);
                ManualResetEvent inputEvent = new(false);

                // Start a timer which will inform the WaitHandle when the time is elapsed
                timer.Elapsed += (sender, e) =>
                {
                    Console.WriteLine("time elapsed...");
                    timerEvent.Set();
                };
                timer.AutoReset = false;
                timer.Start();

                // Wait for input and report it to the WaitHandle
                Task inputTask = Task.Run(() =>
                {
                    Console.ReadKey(true);
                    Console.WriteLine("Input detected................................................");
                    inputEvent.Set();
                });
                WaitHandle.WaitAny(new[] { inputEvent, timerEvent });

                if (inputEvent.WaitOne(0))
                {
                    AgentDeviceConfiguration.StartDeviceConfigurationProcess();
                }
                Console.WriteLine("Starting the agent...");
                AgentDevicesOrchestrator.StartDevicesOrchestrator();
            }
            catch (Exception ex)
            {
                Log.Fatal("The agent as encounter an error : \n", ex);
            }
            finally
            {
                Log.Information("Agent was stopped");
                Log.CloseAndFlush();
            }

        }
    }
}
































//DeviceFactory deviceFactory = new DeviceFactory();

//SnmpHelper snmpHelper = new SnmpHelper();
//string encoded_string = Convert.ToBase64String(Encoding.UTF8.GetBytes("Thomas2024*"));
//NAS_QNAP_Configuration nasConfig = new("P2ssw0rd!", "PASSWORD", "SNMPThomas", "192.168.1.18", 161, "http://192.168.1.18:8080", "Thomas", encoded_string, snmpHelper);

//string[] argsQnap = new[]{ "QNAP", "TS-431" };
//var myNASQNAP = deviceFactory.CreateDevice("myQNAP", "NAS", argsQnap, nasConfig);


//NAS_QNAP_StrategyService nAS_QNAP_StrategyService = new(nasConfig);
//NAS qnapNas = new("myQNAP", "NAS", "QNAP", "TS-431", nAS_QNAP_StrategyService);
//qnapNas.StoragePools = await qnapNas.GetStoragePoolsInfo();









//WindowsRelated_StrategyService windowsRelated_StrategyService = new WindowsRelated_StrategyService();

//var hardDrives = windowsRelated_StrategyService.GetHardDrivesInfo();
//var partitions = windowsRelated_StrategyService.GetDiskPartitionsInfo();
//var volumes = windowsRelated_StrategyService.GetVolumesinfo();
//var cpu = windowsRelated_StrategyService.GetCPUInfo();



//List<Tuple<string, string>> logConfig = new()
//{
//    Tuple.Create<string, string>("System", "10016"),
//    Tuple.Create<string, string>("System", "114"),
//    Tuple.Create<string, string>("Security", "5059"),
//    Tuple.Create<string, string>("Application", "16384"),
//    Tuple.Create<string, string>("Setup", "4"),
//    Tuple.Create<string, string>("Setup", "2"),
//    Tuple.Create<string, string>("Setup", "1"),
//    Tuple.Create<string, string>("Setup", "10"),
//    Tuple.Create<string, string>("Setup", "13"),
//    Tuple.Create<string, string>("Windows PowerShell", "403"),
//    //Tuple.Create<string, string>("Forwarded Events", "4")
//};


//var logs = windowsRelated_StrategyService.GetLogsInfo(logConfig);
//foreach (var item in logs)
//{
//    if (item is WindowsLog windowsLog)
//    {
//        Console.WriteLine(windowsLog.KeyWords);
//    }
    
//}


//var updates = windowsRelated_StrategyService.GetUpdatesInfo();

//SnmpHelper snmpHelper = new SnmpHelper();
//string encoded_string = Convert.ToBase64String(Encoding.UTF8.GetBytes("Thomas2024*"));
//NAS_QNAP_StrategyService qnapNAS_Service = new("P2ssw0rd!", "PASSWORD", "SNMPThomas", "192.168.1.18", 161, "http://192.168.1.18:8080", "Thomas", encoded_string, snmpHelper);
//var storagePool = await qnapNAS_Service.GetStoragePoolsInfo();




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


//HealthStatus_NotificationConfiguration OK_hardDriveStateNotification = new()
//{
//    EnableApplicationNotification = true,
//    EnablePushNotification = true,
//    EnableEmailNotification = false,
//    NotificationSeverity = "Warning",
//    HealthStatus = "OK"
//};

//HealthStatus_NotificationConfiguration ERROR_hardDrivStateNotification = new()
//{
//    EnableApplicationNotification = true,
//    EnablePushNotification = true,
//    EnableEmailNotification = true,
//    NotificationSeverity = "Error",
//    HealthStatus = "Predictive Failure"
//};


//HardDrive hardDrive = new()
//{
//    IndexNumber = 0,
//    Size = 465.76f,
//    HealthStatus = "OK",
//    Model = "CT500MX500SSD1",
//    SerialNumber = "1907E1E9EE33",
//    NotificationConfigurations = new()
//    {
//        OK_hardDriveStateNotification,
//        ERROR_hardDrivStateNotification
//    }
//};





//var statusNotifications = hardDrive.NotificationConfigurations.OfType<HealthStatus_NotificationConfiguration>();
//foreach (var stateNotif in statusNotifications)
//{
//    Console.WriteLine(stateNotif.HealthStatus);
//}

//foreach (var notification in hardDrive.NotificationConfigurations)
//{
//    if (notification is HealthStatus_NotificationConfiguration StateNotification)
//    {
//        Console.WriteLine(StateNotification.HealthStatus);
//    }
//}

//var ooo = windowsRelated_StrategyService.GetUsersInfo();








//foreach (OSUpdate update in windowsRelated_StrategyService.GetUpdatesInfo())
//{
//    if (update is WindowsUpdate windowsUpdate)
//    {
//        Console.WriteLine(windowsUpdate.Title);
//    }

//}




