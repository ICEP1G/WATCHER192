using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Devices;
using WATCHER192.Agent.Exceptions;

namespace WATCHER192.Agent.Helpers
{
    public static class DeviceHelper
    {
        /// <summary>
        /// Assign the correct RAID health status based on the type of RAID used on the device
        /// </summary>
        /// <param name="originalHardDriveCount"></param>
        /// <param name="onlineHardDriveCount"></param>
        /// <param name="raidLevel"></param>
        /// <returns></returns>
        /// <exception cref="RAIDTypeException"></exception>
        public static string AssignRAIDHealthStatus(int originalHardDriveCount, int onlineHardDriveCount, int raidLevel)
        {
            switch (raidLevel)
            {
                case 0:
                    // RAID 0 doesn't have data redundancy so it will be failed even if one disk is missing
                    if (onlineHardDriveCount < originalHardDriveCount)
                        return "Failed";
                    else
                        return "Good";
                case 1:
                    // RAID 1 can tolerate the loss of one disk before considered as failed
                    if (onlineHardDriveCount < originalHardDriveCount - 1)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                case 5:
                    // RAID 5 can tolerate the loss of one disk before considered as failed
                    if (onlineHardDriveCount < originalHardDriveCount - 1)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                case 6:
                    // RAID 6 can tolerate the loss of two disks before considered as failed
                    if (onlineHardDriveCount < originalHardDriveCount - 2)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                case 10:
                    // RAID 10 can tolerate the loss of two disks before considered as failed
                    if (onlineHardDriveCount < originalHardDriveCount - 2)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                case 50:
                    // RAID 50 can tolerate the loss of 1/6 of the disks before considered as failed
                    int minRAID50RequiredDisks = originalHardDriveCount - (originalHardDriveCount / 6);
                    if (onlineHardDriveCount < minRAID50RequiredDisks)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                case 60:
                    // RAID 60 can tolerate the loss of 1/4 of the disks before considered as failed
                    int minRAID60RequiredDisks = originalHardDriveCount - (originalHardDriveCount / 4);
                    if (onlineHardDriveCount < minRAID60RequiredDisks)
                        return "Failed";
                    else if (onlineHardDriveCount < originalHardDriveCount)
                        return "Degraded";
                    else
                        return "Good";
                default:
                    throw new RAIDTypeException($"Impossible to determine the RAID health status for the RAID {raidLevel} level");
            }
        }


        /// <summary>
        /// Override the snapshot file with the newly retrieved data
        /// </summary>
        /// <param name="device"></param>
        /// <exception cref="DeviceSnapshotNotExistingException"></exception>
        public static void OverrideDeviceSnapshot(Device device)
        {
            var jsonOption = new JsonSerializerSettings { Formatting = Formatting.Indented };
            string filePath = Directory.GetCurrentDirectory() + $"\\DevicesSnapshotFiles\\{device.DeviceType}_{device.Name}_snapshot.json";
            File.WriteAllText(filePath, JsonConvert.SerializeObject(device, jsonOption));

            if (!File.Exists(filePath))
            {
                throw new DeviceSnapshotNotExistingException("No snapshot file found in the directory");
            }
        }



        // MSFT_PhysicalDisk
        public static string GetMSFT_PhysicalDisk_HealthStatus(int number)
        {
            string resultStatus = number switch
            {
                0 => "Good",
                1 => "Warning",
                2 => "Predictive Failure",
                5 => "Unknown",
                _ => "Unknown"
            };
            return resultStatus;
        }

        public static string GetMSFT_PhysicalDisk_MediaType(int number)
        {
            string resultStatus = number switch
            {
                0 => "UnSpecified",
                3 => "HDD",
                4 => "SSD",
                5 => "SCM",
                _ => "Unknown"
            };
            return resultStatus;
        }

        // MSFT_Partition
        public static string GetMSFT_Partition_OperationalStatus(int number)
        {
            string resultStatus = number switch
            {
                0 => "Unknown",
                1 => "Online",
                3 => "No Media",
                4 => "Offline",
                5 => "Failed",
                _ => "Unknown"
            };
            return resultStatus;
        }





    }
}
