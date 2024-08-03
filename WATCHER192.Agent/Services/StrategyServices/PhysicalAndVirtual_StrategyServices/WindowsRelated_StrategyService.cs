using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Management;
using System.Net.Http;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Configuration;
using WATCHER192.Agent.Devices.DeviceConfigurations.ServerBay_DeviceConfigurations.ServerBay_DELL_DeviceConfiguration;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.Helpers;
using WUApiLib;

namespace WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices
{
    /// <summary>
    /// Represent a device which use Windows as Operating System.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public class WindowsRelated_StrategyService : IOSRelated_StrategyService
    {
        protected readonly ManagementScope MSFT_SCOPE = new(@"\\.\root\microsoft\windows\storage");
        private readonly AgentConfiguration _agentConfig;

        public WindowsRelated_StrategyService(AgentConfiguration agentConfiguration)
        {
            _agentConfig = agentConfiguration;
        }


        public virtual List<HardDrive> GetHardDrivesInfo()
        {
            List<HardDrive> hardDrives = new();

            ObjectQuery query = new("SELECT * FROM MSFT_PhysicalDisk");
            using (ManagementObjectSearcher searcher = new(MSFT_SCOPE, query))
            {
                var hardDrivesObjects = searcher.Get();
                foreach (ManagementObject driveObj in hardDrivesObjects)
                {
                    string SerialNumber = string.Empty;
                    var win32_DiskDrives = new ManagementObjectSearcher($"SELECT * FROM Win32_DiskDrive WHERE Index={driveObj["DeviceId"]}").Get();
                    foreach (var wi32Drives in win32_DiskDrives)
                    {
                        SerialNumber = wi32Drives["SerialNumber"].ToString().Trim();
                    }

                    HardDrive hardDrive = new()
                    {
                        IndexNumber = Convert.ToInt32(driveObj["DeviceId"]),
                        Model = driveObj["FriendlyName"].ToString(),
                        Type = DeviceHelper.GetMSFT_PhysicalDisk_MediaType((UInt16)driveObj["MediaType"]),
                        Size = GeneralHelper.ConvertByteToGB(driveObj["Size"].ToString()),
                        HealthStatus = DeviceHelper.GetMSFT_PhysicalDisk_HealthStatus((UInt16)driveObj["HealthStatus"]),
                        SerialNumber = SerialNumber
                    };
                    hardDrives.Add(hardDrive);
                }
            }

            return hardDrives;
        }


        public List<DiskPartition> GetDiskPartitionsInfo()
        {
            List<DiskPartition> diskPartitions = new();

            ObjectQuery query = new("SELECT * FROM MSFT_Partition WHERE IsHidden=False");
            using (ManagementObjectSearcher searcher = new(MSFT_SCOPE, query))
            {
                var partitionsObjects = searcher.Get();
                foreach (ManagementObject partitionObj in partitionsObjects)
                {
                    DiskPartition diskPartition = new()
                    {
                        IndexNumber = Convert.ToInt32(partitionObj["PartitionNumber"]) - 1,
                        VolumeLetter = partitionObj["DriveLetter"].ToString(),
                        HardDriveIndexNumber = Convert.ToInt32(partitionObj["DiskNumber"]),
                        Size = GeneralHelper.ConvertByteToGB(partitionObj["Size"].ToString()),
                        OperationalStatus = DeviceHelper.GetMSFT_Partition_OperationalStatus((UInt16)partitionObj["OperationalStatus"]),
                        Bootable = Convert.ToBoolean(partitionObj["IsBoot"])
                    };

                    //// Ne fonctionnera pas, l'index des partitions caché n'est pas dans le même ordre entre MSFT_Partition et win32_DiskPartition
                    //var win32_DiskPartition = new ManagementObjectSearcher($"SELECT * FROM win32_DiskPartition WHERE DiskIndex={partitionObj["DiskNumber"]} AND Index={diskPartition.IndexNumber}").Get();
                    //foreach (var win32Partition in win32_DiskPartition)
                    //{
                    //    diskPartition.Bootable = Convert.ToBoolean(win32Partition["Bootable"]);
                    //    diskPartition.BootPartition = Convert.ToBoolean(win32Partition["BootPartition"]);
                    //    diskPartition.PrimaryPartition = Convert.ToBoolean(win32Partition["PrimaryPartition"]);
                    //    diskPartition.Type = win32Partition["Type"].ToString();
                    //}

                    diskPartitions.Add(diskPartition);
                }
            }
            
            return diskPartitions;
        }


        public List<Volume> GetVolumesinfo()
        {
            List<Volume> volumes = new();

            try
            {
                ObjectQuery query = new("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3"); // Select Only Fixable Local Hard Drives at the moment (You will Need to change it if dealing with Virtual and Network disk)
                using (ManagementObjectSearcher searcher = new(query))
                {
                    var volumesObjects = searcher.Get();
                    foreach (ManagementObject volumeObj in volumesObjects)
                    {
                        string logicalDiskLetter = volumeObj["DeviceId"]?.ToString() ?? null;
                        if (logicalDiskLetter is not null)
                        {
                            logicalDiskLetter = logicalDiskLetter.Remove(logicalDiskLetter.Length - 1);
                        }

                        Volume volume = new()
                        {
                            Name = volumeObj["VolumeName"].ToString(),
                            Size = GeneralHelper.ConvertByteToGB(volumeObj["Size"].ToString()),
                            RemainingSpace = GeneralHelper.ConvertByteToGB(volumeObj["FreeSpace"].ToString()),
                            Letter = Convert.ToChar(logicalDiskLetter)
                        };
                        volumes.Add(volume);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Impossible to get the volumes");

            }
            return volumes;
        }


        public virtual string GetCPUInfo()
        {
            return "lol mdr";
        }


        public virtual string GetRAMInfo()
        {
            throw new NotImplementedException();
        }

        public virtual string GetNetworkInfo()
        {
            throw new NotImplementedException();
        }


        public virtual List<OSUser> GetUsersInfo()
        {
            List<OSUser> usersList = new();

            // Get the users accounts first
            using (ManagementObjectSearcher searcherUserAccount = new("SELECT * FROM Win32_UserAccount WHERE LocalAccount = TRUE"))
            {
                foreach (var userAccount in searcherUserAccount.Get())
                {
                    string username = userAccount["Name"].ToString();
                    bool isDisabled = Convert.ToBoolean(userAccount["Disabled"]);
                    bool isAdmin = false;

                    List<string> groups = new();
                    // Then get their associated groups
                    using (ManagementObjectSearcher searcherLinkedGroup = new("ASSOCIATORS OF {Win32_UserAccount.Domain='" + Environment.MachineName + "',Name='" + username + "'} WHERE ResultClass = Win32_Group"))
                    {
                        foreach (var group in searcherLinkedGroup.Get())
                        {
                            string groupName = group["Name"].ToString();
                            groups.Add(groupName);

                            if (group["SID"].ToString() == "S-1-5-32-544")
                            {
                                isAdmin = true;
                            }
                        }

                        WindowsUser user = new()
                        {
                            Name = username,
                            IsDisabled = isDisabled,
                            IsAdmin = isAdmin,
                            UserGroups = groups
                        };
                        usersList.Add(user);
                    }
                }

                return usersList;
            }
        }


        /// <summary>
        /// Get a list of WindowsLogs by their Log journal (Application, Security, Setup...) and their EventId
        /// </summary>
        /// <param name="eventLogs"></param>
        /// <returns></returns>
        public virtual List<OSlog> GetLogsInfo(List<OSLogConfiguration> logConfigurations)
        {
            List<OSlog> windowsEventlogs = new();
            foreach (var eventLog in logConfigurations)
            {
                if (eventLog is WindowsLogConfiguration windowsLogConfig)
                {
                    EventLogQuery query = new(windowsLogConfig.WindowsJournalName, PathType.LogName, $"*[System[(EventID={windowsLogConfig.WindowsEventId})]]");
                    using (EventLogReader reader = new EventLogReader(query))
                    {
                        for (EventRecord eventRecord = reader.ReadEvent(); eventRecord != null; eventRecord = reader.ReadEvent())
                        {
                            string keyWords = string.Join(", ", eventRecord.KeywordsDisplayNames);
                            WindowsLog log = new()
                            {
                                Journal = eventRecord.LogName,
                                Source = eventRecord.ProviderName,
                                EventId = eventRecord.Id,
                                Level = eventRecord.LevelDisplayName,
                                User = eventRecord.UserId?.ToString(),
                                OPCode = eventRecord.OpcodeDisplayName,
                                TimeCreated = eventRecord.TimeCreated,
                                Category = eventRecord.TaskDisplayName,
                                Computer = eventRecord.MachineName,
                                Message = eventRecord.FormatDescription(),
                                KeyWords = keyWords
                            };
                            windowsEventlogs.Add(log);
                        }
                    }
                } 
            }
            if (windowsEventlogs is not null || windowsEventlogs.Count > 0)
            {
                // todo : save to database
                //HttpClient httpClient = new();
                //httpClient.BaseAddress = new Uri(_agentConfig.ConnectionStrings.apiConnection);

            }
            return windowsEventlogs;
        }


        public virtual List<OSUpdate> GetUpdatesInfo()
        {
            List<OSUpdate> updates = new();

            var updateSession = new UpdateSession();
            var updateSearcher = updateSession.CreateUpdateSearcher();
            var searchResult = updateSearcher.Search("IsInstalled=0");

            foreach (IUpdate5 update in searchResult.Updates)
            {
                WindowsUpdate newUpdate = new()
                {
                    Id = update.Identity.UpdateID,
                    Title = update.Title,
                    Description = update.Description,
                    IsMandatory = update.IsMandatory,
                    Type = update.Type.ToString(),
                    IsBeta = update.IsBeta,
                    RebootRequired = update.RebootRequired,
                    AutoDownloadType = update.AutoDownload.ToString()
                };
                updates.Add(newUpdate);
            }

            return updates;
        }

        public List<StoragePool> GetStoragePoolsInfo()
        {
            throw new NotImplementedException();
        }
    }
}
