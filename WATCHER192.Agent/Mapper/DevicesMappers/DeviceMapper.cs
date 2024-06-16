using Riok.Mapperly.Abstractions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.LogEvents;
using WATCHER192.Agent.DeviceItems.Users;
using WATCHER192.Agent.Devices;
using WATCHER192.Shared.DTOs.DeviceDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs;

namespace WATCHER192.Agent.Mapper
{
    public static class DeviceMapper
    {

        public static List<DeviceDTO> MapDevicesToDeviceDTOs(List<Device> device)
        {
            List<DeviceDTO> deviceDTOs = new();
            List<NAS> nasList = device.OfType<NAS>().ToList();
            List<ServerBay> serverBays = device.OfType<ServerBay>().ToList();
            List<VirtualDevice> virtualDevices = device.OfType<VirtualDevice>().ToList();
            List<PhysicalDevice> physicalDevices = device.OfType<PhysicalDevice>().ToList();

            foreach (NAS nas in nasList)
            {
                NASDTO nasDTO = MapNASToNASDTO(nas);
                deviceDTOs.Add(nasDTO);
            }

            foreach (ServerBay serverBay in serverBays)
            {
                ServerBayDTO serverBayDTO = MapServerBayToServerBayDTO(serverBay);
                deviceDTOs.Add(serverBayDTO);
            }

            foreach (VirtualDevice virtualDevice in virtualDevices)
            {
                VirtualDeviceDTO virtualDeviceDTO = MapVirtualDeviceToVirtualDeviceDTO(virtualDevice);
                deviceDTOs.Add(virtualDeviceDTO);
            }

            foreach (PhysicalDevice physicalDevice in physicalDevices)
            {
                PhysicalDeviceDTO physicalDeviceDTO = MapPhysicalDeviceToPhysicalDeviceDTO(physicalDevice);
                deviceDTOs.Add(physicalDeviceDTO);
            }

            return deviceDTOs;
        }


        public static NASDTO MapNASToNASDTO(NAS nas)
        {
            NASDTO nasDTO = new()
            {
                Id = nas.Id,
                Name = nas.Name,
                DeviceType = nas.DeviceType,
                Brand = nas.Brand,
                Model = nas.Model,
                StoragePools = DeviceItemsMapper.MapStoragePoolsToStoragePoolDTOs(nas.StoragePools),
            };
            return nasDTO;
        }

        public static ServerBayDTO MapServerBayToServerBayDTO(ServerBay serverBay)
        {
            ServerBayDTO serverBayDTO = new()
            {
                Id = serverBay.Id,
                Name = serverBay.Name,
                DeviceType = serverBay.DeviceType,
                Brand = serverBay.Brand,
                Model = serverBay.Model,
                StoragePools = DeviceItemsMapper.MapStoragePoolsToStoragePoolDTOs(serverBay.StoragePools),
            };
            return serverBayDTO;
        }

        public static VirtualDeviceDTO MapVirtualDeviceToVirtualDeviceDTO(VirtualDevice virtualDevice)
        {
            VirtualDeviceDTO virtualDeviceDTO = new()
            {
                Id = virtualDevice.Id,
                Name = virtualDevice.Name,
                DeviceType = virtualDevice.DeviceType,
                OperatingSystem = virtualDevice.OperatingSystem,
                Distribution = virtualDevice.Distribution,
                ServerOrComputer = virtualDevice.ServerOrComputer,
                DiskPartitions = DeviceItemsMapper.MapDiskPartitionsToDiskPartitionDTOs(virtualDevice.DiskPartitions),
                Volumes = DeviceItemsMapper.MapVolumesToVolumeDTOs(virtualDevice.Volumes),
                CPU = DeviceItemsMapper.MapCPUToCPUDTO(virtualDevice.CPU),
                RAM = DeviceItemsMapper.MapRAMToRAMDTO(virtualDevice.RAM),
                Network = DeviceItemsMapper.MapNetworkToNetworkDTO(virtualDevice.Network),
                Users = DeviceItemsMapper.MapOsUsersToOSUserDTOs(virtualDevice.Users),
                Updates = DeviceItemsMapper.MapOsUpdatesToOSUpdateDTOs(virtualDevice.Updates),
                LogConfigurations = DeviceItemsMapper.MapOsLogsConfigurationToOSLogConfigurationDTOs(virtualDevice.LogConfigurations),
                // Todo: implemant logs
            };
            return virtualDeviceDTO;
        }

        public static PhysicalDeviceDTO MapPhysicalDeviceToPhysicalDeviceDTO(PhysicalDevice physicalDevice)
        {
            PhysicalDeviceDTO PhysicalDeviceDTO = new()
            {
                Id = physicalDevice.Id,
                Name = physicalDevice.Name,
                DeviceType = physicalDevice.DeviceType,
                OperatingSystem = physicalDevice.OperatingSystem,
                Distribution = physicalDevice.Distribution,
                ServerOrComputer = physicalDevice.ServerOrComputer,
                HardDrives = DeviceItemsMapper.MapHardDrivesToHardDriveDTOs(physicalDevice.HardDrives),
                DiskPartitions = DeviceItemsMapper.MapDiskPartitionsToDiskPartitionDTOs(physicalDevice.DiskPartitions),
                Volumes = DeviceItemsMapper.MapVolumesToVolumeDTOs(physicalDevice.Volumes),
                CPU = DeviceItemsMapper.MapCPUToCPUDTO(physicalDevice.CPU),
                RAM = DeviceItemsMapper.MapRAMToRAMDTO(physicalDevice.RAM),
                Network = DeviceItemsMapper.MapNetworkToNetworkDTO(physicalDevice.Network),
                Users = DeviceItemsMapper.MapOsUsersToOSUserDTOs(physicalDevice.Users),
                Updates = DeviceItemsMapper.MapOsUpdatesToOSUpdateDTOs(physicalDevice.Updates),
                LogConfigurations = DeviceItemsMapper.MapOsLogsConfigurationToOSLogConfigurationDTOs(physicalDevice.LogConfigurations),
                StoragePools = DeviceItemsMapper.MapStoragePoolsToStoragePoolDTOs(physicalDevice.StoragePools),
                RAIDControllers = physicalDevice.RAIDControllers.Select(rc => DeviceItemsMapper.MapRAIDControllersToRAIDControllerDTOs(rc)).ToList(),
                // Todo: implemant logs and LinkableServerBays
            };
            return PhysicalDeviceDTO;
        }



    }


}
