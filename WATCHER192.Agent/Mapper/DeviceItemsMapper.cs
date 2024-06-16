using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UpdatesDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs;

namespace WATCHER192.Agent.Mapper
{
    public static class DeviceItemsMapper
    {
        public static List<HardDriveDTO> MapHardDrivesToHardDriveDTOs(List<HardDrive> hardDrives)
        {
            List<HardDriveDTO> hardDrivesDTOList = new();
            foreach (HardDrive hardDrive in hardDrives)
            {
                HardDriveDTO hdDTO = new()
                {
                    HealthStatus = hardDrive.HealthStatus,
                    IndexNumber = hardDrive.IndexNumber,
                    SerialNumber = hardDrive.SerialNumber,
                    Model = hardDrive.Model,
                    Type = hardDrive.Type,
                    Size = hardDrive.Size,
                    Temperature = hardDrive.Temperature,
                    IsOnline = hardDrive.IsOnline,
                    DeviceId = hardDrive.DeviceId,
                    DeviceName = hardDrive.DeviceName,
                    NotificationConfigurations = hardDrive.NotificationConfigurations,
                };
                hardDrivesDTOList.Add(hdDTO);
            }
            return hardDrivesDTOList;
        }

        public static List<DiskPartitionDTO> MapDiskPartitionsToDiskPartitionDTOs(List<DiskPartition> diskPartitions)
        {
            List<DiskPartitionDTO> partitionsDTOs = new();
            foreach (DiskPartition partition in diskPartitions)
            {
                DiskPartitionDTO diskPartitionDTO = new()
                {
                    HardDriveIndexNumber = partition.HardDriveIndexNumber,
                    IndexNumber = partition.IndexNumber,
                    VolumeLetter = partition.VolumeLetter,
                    Size = partition.Size,
                    Type = partition.Type,
                    Bootable = partition.Bootable,
                    BootPartition = partition.BootPartition,
                    IsOnline = partition.IsOnline,
                    OperationalStatus = partition.OperationalStatus,
                    PrimaryPartition = partition.PrimaryPartition,
                    DeviceId = partition.DeviceId,
                    DeviceName = partition.DeviceName,
                    NotificationConfigurations = partition.NotificationConfigurations,
                };
                partitionsDTOs.Add(diskPartitionDTO);
            }
            return partitionsDTOs;
        }

        public static List<VolumeDTO> MapVolumesToVolumeDTOs(List<Volume> volumes)
        {

            List<VolumeDTO> volumeDTOs = new();
            foreach (Volume volume in volumes)
            {
                VolumeDTO volumeDTO = new()
                {
                    Letter = volume.Letter,
                    Name = volume.DeviceName,
                    Size = volume.Size,
                    RemainingSpace = volume.RemainingSpace,
                    RAIDHealthStatus = volume.RAIDHealthStatus,
                    HealthStatus = volume.HealthStatus,
                    IsOnline = volume.IsOnline,
                    DeviceId = volume.DeviceId,
                    DeviceName = volume.DeviceName,
                    NotificationConfigurations = volume.NotificationConfigurations,
                };
                volumeDTOs.Add(volumeDTO);
            }
            return volumeDTOs;
        }

        public static List<OSUserDTO> MapOsUsersToOSUserDTOs(List<OSUser> users)
        {
            List<OSUserDTO> userDTOs = new();
            List<WindowsUser> windowsUsers = users.OfType<WindowsUser>().ToList();
            List<LinuxUser> linuxUsers = users.OfType<LinuxUser>().ToList();

            foreach (WindowsUser windowsUser in windowsUsers)
            {
                WindowsUserDTO windowsUserDTO = new()
                {
                    Name = windowsUser.Name,
                    OSType = windowsUser.OSType,
                    IsDisabled = windowsUser.IsDisabled,
                    IsAdmin = windowsUser.IsAdmin,
                    UserGroups = windowsUser.UserGroups,
                };
                userDTOs.Add(windowsUserDTO);
            }

            foreach (LinuxUser linuxUser in linuxUsers)
            {
                throw new NotImplementedException();
            }

            return userDTOs;
        }

        public static List<OSUpdateDTO> MapOsUpdatesToOSUpdateDTOs(List<OSUpdate> updates)
        {
            List<OSUpdateDTO> updateDTOs = new();
            List<WindowsUpdate> windowsUpdates = updates.OfType<WindowsUpdate>().ToList();
            List<LinuxUpdate> linuxUpdates = updates.OfType<LinuxUpdate>().ToList();

            foreach (WindowsUpdate windowsUser in windowsUpdates)
            {
                WindowsUpdateDTO windowsUserDTO = new()
                {
                    Id = windowsUser.Id,
                    OSType = windowsUser.OSType,
                    Type = windowsUser.Type,
                    Title = windowsUser.Title,
                    Description = windowsUser.Description,
                    IsBeta = windowsUser.IsBeta,
                    IsMandatory = windowsUser.IsMandatory,
                    RebootRequired = windowsUser.RebootRequired,
                    AutoDownloadType = windowsUser.AutoDownloadType,
                };
                updateDTOs.Add(windowsUserDTO);
            }

            foreach (LinuxUpdate linuxUpdate in linuxUpdates)
            {
                throw new NotImplementedException();
            }

            return updateDTOs;
        }

        public static List<OSLogConfigurationDTO> MapOsLogsConfigurationToOSLogConfigurationDTOs(List<OSLogConfiguration> logConfigs)
        {
            List<OSLogConfigurationDTO> logConfigDTOs = new();
            List<WindowsLogConfiguration> windowsLogConfigs = logConfigs.OfType<WindowsLogConfiguration>().ToList();
            List<LinuxLogConfiguration> linuxLogConfigs = logConfigs.OfType<LinuxLogConfiguration>().ToList();

            foreach (WindowsLogConfiguration windowsLogConfig in windowsLogConfigs)
            {
                WindowsLogConfigurationDTO windowsLogConfigDTO = new()
                {
                    OSType = windowsLogConfig.OSType,
                    WindowsEventId = windowsLogConfig.WindowsEventId,
                    WindowsJournalName = windowsLogConfig.WindowsJournalName,
                    Label = windowsLogConfig.Label,
                    NotificationConfigurations = windowsLogConfig.NotificationConfigurations,
                    CreationDate = windowsLogConfig.CreationDate,

                };
                logConfigDTOs.Add(windowsLogConfigDTO);
            }

            foreach (LinuxLogConfiguration linuxLogConfig in linuxLogConfigs)
            {
                throw new NotImplementedException();
            }

            return logConfigDTOs;
        }

        public static List<OSLogDTO> MapOsLogsToOSLogDTOs(List<OSlog> logs)
        {
            List<OSLogDTO> logDTOs = new();
            List<WindowsLog> windowsLogs = logs.OfType<WindowsLog>().ToList();
            List<LinuxLog> linuxLogs = logs.OfType<LinuxLog>().ToList();

            foreach (WindowsLog windowsLog in windowsLogs)
            {
                WindowsLogDTO windowsLogDTO = new()
                {
                    KeyWords = windowsLog.KeyWords,
                    OSType = windowsLog.OSType,
                    EventId = windowsLog.EventId,
                    Journal = windowsLog.Journal,
                    Category = windowsLog.Category,
                    Level = windowsLog.Level,
                    TimeCreated = windowsLog.TimeCreated,
                    Message = windowsLog.Message,
                    OPCode = windowsLog.OPCode,
                    Source = windowsLog.Source,
                    Computer = windowsLog.Computer,
                    User = windowsLog.User,
                };
                logDTOs.Add(windowsLogDTO);
            }

            foreach (LinuxLog linuxLog in linuxLogs)
            {
                throw new NotImplementedException();
            }

            return logDTOs;
        }

        public static RAIDControllerDTO MapRAIDControllersToRAIDControllerDTOs(RAIDController raidController)
        {
            RAIDControllerDTO raidControllerDTO = new()
            {
                Id = raidController.Id,
                Name = raidController.Name,
                RAIDLevel = raidController.RAIDLevel,
                RAIDDiskCount = raidController.RAIDDiskCount,
                RAIDCorrespondingDiskList = raidController.RAIDCorrespondingDiskList,
                RAIDHealthStatus = raidController.RAIDHealthStatus,
                DeviceId = raidController.DeviceId,
                DeviceName = raidController.DeviceName,
                NotificationConfigurations = raidController.NotificationConfigurations,
            };
            return raidControllerDTO;
        }

        public static List<StoragePoolDTO> MapStoragePoolsToStoragePoolDTOs(List<StoragePool> storagePools)
        {
            List<StoragePoolDTO> storagePoolDTOs = new();
            foreach (StoragePool storagePool in storagePools)
            {
                StoragePoolDTO storagePoolDTO = new()
                {
                    Id = storagePool.Id,
                    Name = storagePool.Name,
                    Index = storagePool.Index,
                    Size = storagePool.Size,
                    RemainingSpace = storagePool.RemainingSpace,
                    RAIDHealthStatus = storagePool.RAIDHealthStatus,
                    DeviceId= storagePool.DeviceId,
                    DeviceName= storagePool.DeviceName,
                    NotificationConfiguration = storagePool.NotificationConfigurations,
                    HardDrives = MapHardDrivesToHardDriveDTOs(storagePool.HardDrives),
                    Volumes = MapVolumesToVolumeDTOs(storagePool.Volumes),
                    RAIDController = MapRAIDControllersToRAIDControllerDTOs(storagePool.RAIDController),
                };
                storagePoolDTOs.Add(storagePoolDTO);
            }
            return storagePoolDTOs;
        }

        public static CPUDTO MapCPUToCPUDTO(CPU cpu)
        {
            CPUDTO cpuDTO = new()
            {
                
            };
            return cpuDTO;
        }

        public static RAMDTO MapRAMToRAMDTO(RAM ram)
        {
            RAMDTO ramDTO = new()
            {

            };
            return ramDTO;
        }

        public static NetworkDTO MapNetworkToNetworkDTO(Network network)
        {
            NetworkDTO networkDTO = new()
            {

            };
            return networkDTO;
        }

    }
}
