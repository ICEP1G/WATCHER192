// See https://aka.ms/new-console-template for more information

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Configuration;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Timers;
using WATCHER192.Agent.Agent;
using WATCHER192.Agent.Devices;
using WATCHER192.Shared.Services;
using Timer = System.Timers.Timer;

namespace WATCHER192.Agent // Note: actual namespace depends on the project name.
{
    public static class Program
    {
        /// <summary>
        /// Change the agent configuration file when the configuration is updated
        /// </summary>
        /// <param name="agentConfig"></param>
        /// <returns></returns>
        public static IConfigurationRoot ChangeLocalAgentConfigurationFile(LocalAgentConfiguration localAgentConfig)
        {
            // Create a dictionary with the class name and the object in order to get the name of the class when serializing the json
            var jsonObject = new Dictionary<string, LocalAgentConfiguration> { { "LocalAgentConfiguration", localAgentConfig } };

            // Write the new value in the config file
            var jsonOption = new JsonSerializerSettings { Formatting = Formatting.Indented };
            File.WriteAllText("localagentconfiguration.json", JsonConvert.SerializeObject(jsonObject, jsonOption));

            // Create the new configuration
            var configBuilder = new ConfigurationBuilder();
            configBuilder.AddJsonFile("localagentconfiguration.json", false);
            var newConfiguration = configBuilder.Build();

            return newConfiguration;
        }


        public static IConfigurationRoot ReloadConfigurationToGetAllAgentDevices(LocalAgentConfiguration localAgentConfig)
        {
            DirectoryInfo deviceSnapshotDirectory = new(AppContext.BaseDirectory + "DeviceSnapshotFiles");
            FileInfo[] deviceConfigFiles = deviceSnapshotDirectory.GetFiles();

            ConfigurationBuilder configBuilder = new();
            foreach (FileInfo deviceConfigFile in deviceConfigFiles)
            {
                configBuilder.AddJsonFile($"{deviceConfigFile.Name}", false);
            }

            IConfigurationRoot newConfiguration = configBuilder.Build();

            return newConfiguration;
        }



        //public static ServiceProvider GetConfiguration()
        //{
        //    var services = new ServiceCollection();
        //    var builder = new ConfigurationBuilder()
        //        .SetBasePath(AppContext.BaseDirectory)
        //        .AddJsonFile("appsettings.json", false)
        //        .AddJsonFile("localagentconfiguration.json", false);
        //    var configuration = builder.Build();

        //    // Add needed services
        //    services.AddSingleton<IConfiguration>(configuration);
        //    services.AddHostedService<AgentDevicesOrchestrator>();

        //    // Bind all configuration file to their class equivalent
        //    services.Configure<AgentConfiguration>(configuration.GetSection("AgentConfiguration"));
        //    services.Configure<LocalAgentConfiguration>(configuration.GetSection("LocalAgentConfiguration"));
        //    ServiceProvider serviceProvider = services.BuildServiceProvider();

        //    // Create the Logger using the configuration JSON file
        //    Log.Logger = new LoggerConfiguration()
        //        .ReadFrom.Configuration(configuration)
        //        .CreateLogger();

        //    return serviceProvider;
        //}

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, configuration) =>
                {
                    configuration.Sources.Clear();
                    var env = hostingContext.HostingEnvironment;

                    configuration.SetBasePath(AppContext.BaseDirectory)
                                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                                .AddJsonFile("localagentconfiguration.json", optional: true, reloadOnChange: true)
                                .AddEnvironmentVariables();

                    if (args != null)
                    {
                        configuration.AddCommandLine(args);
                    }

                })
                .ConfigureServices((hostContext, services) =>
                {
                    // Register the AgentDevicesOrchestrator service
                    services.AddHostedService<AgentDevicesOrchestrator>();

                    // Bind all configuration file to their class equivalent
                    services.Configure<AgentConfiguration>(hostContext.Configuration.GetSection("AgentConfiguration"));
                    services.Configure<LocalAgentConfiguration>(hostContext.Configuration.GetSection("LocalAgentConfiguration"));

                    // Register the AgentConfiguration and LocalAgentConfiguration services
                    services.AddSingleton(hostContext.Configuration.GetSection("AgentConfiguration").Get<AgentConfiguration>());
                    services.AddSingleton(hostContext.Configuration.GetSection("LocalAgentConfiguration").Get<LocalAgentConfiguration>());

                    // Create the Logger using the configuration JSON file
                    Log.Logger = new LoggerConfiguration()
                        .ReadFrom.Configuration(hostContext.Configuration)
                        .CreateLogger();


                    //----------------------Retrieving all the devices registered by the agent---------------------//
                    //---------------------------------------------------------------------------------------------//
                    // Get all the devices snapshot from their configuration files
                    DirectoryInfo deviceSnapshotDirectory = new(AppContext.BaseDirectory + "DevicesSnapshotFiles");
                    if (!deviceSnapshotDirectory.Exists)
                    {
                        Directory.CreateDirectory(deviceSnapshotDirectory.FullName);
                    }

                    FileInfo[] deviceConfigFiles = deviceSnapshotDirectory.GetFiles();

                    // Instanciate the DeviceFactory service directly from the host
                    DeviceFactory deviceFactory = new(hostContext.Configuration.GetSection("AgentConfiguration").Get<AgentConfiguration>());

                    List<Device> devices = new();
                    // Loop on each device snapshot file in order to create and retrieve the proper devices reconstructed from the DeviceFactory
                    foreach (FileInfo deviceConfigFile in deviceConfigFiles)
                    {
                        dynamic jsonObject = JsonConvert.DeserializeObject(File.ReadAllText(deviceConfigFile.FullName));
                        Device device = deviceFactory.InstanciateDevice(jsonObject);

                        devices.Add(device);
                    }

                    services.AddSingleton(new DevicesSnapshots { DeviceSnapshotList = devices });
                    services.AddOptions<DevicesSnapshots>()
                        .Configure<IOptionsMonitor<DevicesSnapshots>>((settings, options) =>
                        {
                            settings.DeviceSnapshotList = options.CurrentValue.DeviceSnapshotList;
                        });

                });


        public static async Task Main(string[] args)
        {
            // Instanciate the whole application by injecting the configurations and all the services needed
            IHost host = CreateHostBuilder(args).Build();
            

            AgentConfiguration agentConfig = host.Services.GetRequiredService<IOptions<AgentConfiguration>>().Value;
            LocalAgentConfiguration localAgentConfig = host.Services.GetRequiredService<IOptionsMonitor<LocalAgentConfiguration>>().CurrentValue;
            DevicesSnapshots devicesSnapshots = host.Services.GetRequiredService<DevicesSnapshots>();

            // Get the configuration and services needed
            //var configServiceProvider = GetConfiguration();
            //AgentConfiguration agentConfig = configServiceProvider.GetRequiredService<IOptions<AgentConfiguration>>().Value;
            //LocalAgentConfiguration localAgentConfig = configServiceProvider.GetRequiredService<IOptionsMonitor<LocalAgentConfiguration>>().CurrentValue;


            //------------Start the application------------//
            Log.Information("WATCHER192 launch procedure was started");
            Console.WriteLine("Welcome to WATCHER.192");
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(2));
                // Add a device if this is the first time the agent is launched on the device
                if (localAgentConfig.IsAlreadyInstalled is false)
                {
                    AgentDeviceConfiguration agentDeviceConfiguration = new(agentConfig);
                    await agentDeviceConfiguration.StartDeviceInstallationProcess();

                    // After the first time the agent is launch we need to modify the local config file by indicating that the agent was already installed
                    localAgentConfig.IsAlreadyInstalled = true;
                    ChangeLocalAgentConfigurationFile(localAgentConfig);

                    Console.WriteLine("What do you want to do ?");
                    Console.WriteLine("1. Add a new device");
                    Console.WriteLine("2. Configure an existing device");
                    Console.WriteLine("3. Start the agent");
                    Console.WriteLine("4. Stop the agent");
                    string userInput = Console.ReadLine();
                    if (userInput == "1")
                    {
                        await agentDeviceConfiguration.StartDeviceInstallationProcess();
                    }
                    else if (userInput == "2")
                    {
                        agentDeviceConfiguration.StartDeviceConfigurationProcess();
                    }
                    else if (userInput == "3")
                    {
                    }
                    else
                    {
                        Console.WriteLine("The agent is stopping...");
                        Environment.Exit(0);
                    }
                }

                Console.WriteLine($"The agent will start after {localAgentConfig.StartWaitingTime} seconds if no input is detected.");
                Console.WriteLine("..............................................................");
                Console.WriteLine("Please press any key if you want to configure the agent.......");

                Timer timer = new Timer(localAgentConfig.StartWaitingTime * 1000);
                ManualResetEvent timerEvent = new(false);
                ManualResetEvent inputEvent = new(false);

                // Start a timer which will inform the WaitHandle when the time is elapsed
                timer.Elapsed += (sender, elapsedEventArgs) =>
                {
                    //Console.WriteLine("time elapsed...");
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

                // If an input is detected it will display the configuration menu
                if (inputEvent.WaitOne(0))
                {
                    bool isChoosing = true;
                    while (isChoosing)
                    {
                        Console.WriteLine("What do you want to do ?");
                        Console.WriteLine("1. Add a new device");
                        Console.WriteLine("2. Configure an existing device");
                        Console.WriteLine("3. Start the agent");
                        Console.WriteLine("4. Stop the agent");
                        string userInput = Console.ReadLine();
                        if (userInput == "1")
                        {
                            // Add a client or a new device
                            bool newDeviceNeeded = true;
                            while (newDeviceNeeded)
                            {
                                AgentDeviceConfiguration agentDeviceConfiguration = new(agentConfig);
                                await agentDeviceConfiguration.StartDeviceInstallationProcess();

                                newDeviceNeeded = false;
                            }
                        }
                        else if (userInput == "2")
                        {
                            // Update the configuration of a monitored device
                            AgentDeviceConfiguration agentDeviceConfiguration = new(agentConfig);
                            agentDeviceConfiguration.StartDeviceConfigurationProcess();
                        }
                        else if (userInput == "3")
                        {
                            isChoosing = false;
                            break;
                        }
                        else
                        {
                            isChoosing = false;
                            Console.WriteLine("The agent is stopping...");
                            Environment.Exit(0);
                        }
                    }
                }

                // Start the monitoring of all the devices monitored by the agent on this device
                Console.WriteLine("Starting the agent...");

                await host.RunAsync();
                AgentDevicesOrchestrator devicesOrchestrator = new(agentConfig, localAgentConfig, host.Services.GetRequiredService<IServiceScopeFactory>(), devicesSnapshots);

                CancellationToken cancellationToken = new();
                await devicesOrchestrator.StartAsync(cancellationToken);

            }
            catch (Exception ex)
            {
                Log.Fatal("The agent as encounter an error : \n {errorStackTrace}", ex.StackTrace);
            }
            finally
            {
                Log.Information("Agent was stopped");
                Log.CloseAndFlush();
            }

        }



        //public static List<Device> GetAllDevicesFromTheAgent()
        //{

        //}


    }
}
































//DeviceFactory deviceFactory = new DeviceFactory();

//SnmpHelper snmpHelper = new SnmpHelper();
//string encoded_string = Convert.ToBase64String(Encoding.UTF8.GetBytes("Thomas2024*"));
//NAS_QNAP_Configuration nasConfig = new("P2ssw0rd!", "PASSWORD", "SNMPThomas", "169.254.10.97", 161, "http://169.254.10.97:8080", "Thomas", encoded_string, snmpHelper);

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




