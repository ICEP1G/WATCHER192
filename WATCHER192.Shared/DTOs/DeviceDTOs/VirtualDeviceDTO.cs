using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UpdatesDTOs;
using WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs;

namespace WATCHER192.Shared.DTOs.DeviceDTOs
{
    public class VirtualDeviceDTO : DeviceDTO
    {
        public VirtualDeviceDTO()
        {
        }



        public override int Id { get; set; }
        public override string Name { get; set; }
        public override string DeviceType { get; set; }
        public string OperatingSystem { get; set; }
        public string Distribution { get; set; }
        public string ServerOrComputer { get; set; }

        public List<DiskPartitionDTO> DiskPartitions { get; set; } = new();
        public List<VolumeDTO> Volumes { get; set; } = new();
        public CPUDTO CPU { get; set; }
        public RAMDTO RAM { get; set; }
        public NetworkDTO Network { get; set; }
        public List<OSUserDTO> Users { get; set; } = new();
        public List<OSLogDTO> Logs { get; set; }
        public List<OSLogConfigurationDTO> LogConfigurations { get; set; } = new();
        public List<OSUpdateDTO> Updates { get; set; } = new();

    }
}
