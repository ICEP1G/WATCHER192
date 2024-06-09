using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Devices.DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;
using WATCHER192.Agent.Devices.DeviceConfigurations.ServerBay_DeviceConfigurations.ServerBay_DELL_DeviceConfiguration;
using WATCHER192.Agent.Exceptions;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices;
using WATCHER192.Agent.Services.StrategyServices.ServerBay_StrategyServices;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Shared.DTOs.DeviceDTOs;

namespace WATCHER192.Agent.Services
{
    public class DevicesConfigurationService
    {
        public DevicesConfigurationService()
        {
            
        }


        /// <summary>
        /// Allow to retrieve the propper configuration for a specific device
        /// </summary>
        /// <param name="device"></param>
        /// <returns></returns>
        /// <exception cref="DeviceUnknownException"></exception>
        public IDeviceConfiguration CreateDeviceConfiguration(AgentInstallDeviceDTO device)
        {
            switch (device.DeviceType)
            {
                case "NAS":
                    switch (device.Brand) // Brand
                    {
                        case "QNAP":
                            switch (device.Model) // Model
                            {
                                case "TS-431P":
                                    return CreateNAS_QNAP_Configuration(device);
                                default:
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                    break;
                case "ServerBay":
                    switch (device.Brand) // Brand
                    {
                        case "DELL":
                            switch (device.Model) // Model
                            {
                                case "iDRAC 9":
                                    return CreateServerBay_DELL_iDRAC_Configuration(device);
                                default:
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    // PhysicalDevice or VirtualDevice (Server just like computer)
                    return null;
            }
            throw new DeviceUnknownException($"No device configuration possible for this type of device : {device.DeviceType}");
        }


        /// <summary>
        /// Allow to retrieve the configuration of a NAS QNAP TS-431P from the user by console communication
        /// </summary>
        /// <param name="device"></param>
        /// <returns></returns>
        private IDeviceConfiguration CreateNAS_QNAP_Configuration(AgentInstallDeviceDTO device)
        {
            NAS_QNAP_Configuration qnapConfig = new();
            bool isConfiguring = true;
            while (isConfiguring)
            {
                try
                {
                    Console.WriteLine($"The NAS {device.Brand} {device.Model} need more informations in order to be monitored...");

                    // SNMP configuration
                    Console.WriteLine("Please let's configure the SNMP connection to the device...");
                    Console.WriteLine("In order to be correctly configured be sure the identification protocol is set to HMAC-SHA and the privacy protocol to CBC-DES");
                    Console.WriteLine("Please enter the IP Address of the device (without the port)");
                    qnapConfig.SnmpIpAddress = Console.ReadLine();
                    Console.WriteLine("Please enter the Port (usually 161 or 162)");
                    qnapConfig.SnmpPort = int.Parse(Console.ReadLine());
                    Console.WriteLine("Please enter the Community (It can be identified by 'User name' on the device)");
                    qnapConfig.SnmpCommunity = Console.ReadLine();
                    Console.WriteLine("Please enter the identification password");
                    qnapConfig.SnmpPassword = Console.ReadLine();
                    Console.WriteLine("Please enter the privacy password");
                    qnapConfig.SnmpPrivPassword = Console.ReadLine();

                    // HTTP configuration
                    Console.WriteLine("Now let's configure the HTTP connection to the device...");
                    Console.WriteLine("Please enter the IP Address of the device (with the port if you want HTTPS)");
                    qnapConfig.HttpAddress = Console.ReadLine();
                    Console.WriteLine("Please enter the username");
                    qnapConfig.UserName = Console.ReadLine();
                    Console.WriteLine("Please enter the password");
                    qnapConfig.Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(Console.ReadLine()));

                    // Check that all fields are filled, if not display the issue to the user
                    var context = new ValidationContext(qnapConfig, serviceProvider: null, items: null);
                    var results = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(qnapConfig, context, results, true) is true)
                    {
                        Console.WriteLine("Something is missing or is wrong in the informations received :");
                        results.ForEach(results => Console.WriteLine(results.ErrorMessage));
                        continue;
                    }

                    Console.WriteLine("Configuration file seem's valid");
                    isConfiguring = false;

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something turned wrong, do you want to retry ? (y/n)");
                    string userInput = Console.ReadLine();
                    if (userInput == "y")
                        continue;
                    else
                        isConfiguring = false;
                }

            }
            return qnapConfig;
        }


        private IDeviceConfiguration CreateServerBay_DELL_iDRAC_Configuration(AgentInstallDeviceDTO device)
        {
            // TO DO : implement the functionnality
            throw new NotImplementedException();
        }



    }
}
