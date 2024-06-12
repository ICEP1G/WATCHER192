using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.EqualityComparer;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.Notifications;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Agent.Services
{
    /// <summary>
    /// A static service which allow to compare two equivalents list of elements from the same device
    /// </summary>
    public static class DeviceCompareService
    {

        /// <summary>
        /// Compare the newly retrieved hard drives with the the actual ones and assign them the correct values
        /// </summary>
        /// <param name="actualHardDrives"></param>
        /// <param name="hardDrivesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<HardDrive> CompareHardDrives(List<HardDrive> actualHardDrives, List<HardDrive> hardDrivesToCompare, string deviceType)
        {
            // Update the state for all missing hard drives on the monitored device
            if (actualHardDrives.Count > hardDrivesToCompare.Count)
            {
                // Physical devices don't have a static index like other devices so we need to target other properties to check for equality
                if (deviceType == "PhysicalDevice")
                {
                    actualHardDrives.Except(hardDrivesToCompare, new HardDriveComparer(hd => new { hd.SerialNumber, hd.Model })).ToList()
                        .ForEach(actualHD => actualHD.IsOnline = false);
                }
                else
                {
                    actualHardDrives.Except(hardDrivesToCompare, new HardDriveComparer(hd => new { hd.IndexNumber })).ToList()
                        .ForEach(actualHD => actualHD.IsOnline = false);
                }
            }
            else
            {
                hardDrivesToCompare.ForEach(hd => { hd.IsOnline = true; });
            }


            // Update the properties of the actual hard drives from the monitored device
            if (deviceType == "PhysicalDevice")
            {
                actualHardDrives.Join(hardDrivesToCompare,
                         actualHD => new { actualHD.SerialNumber, actualHD.Model },
                         hdToCompare => new { hdToCompare.SerialNumber, hdToCompare.Model },
                         (actualHD, hdToCompare) => new { Actual = actualHD, ToCompare = hdToCompare }).ToList()
                .ForEach(pair =>
                {
                    pair.Actual.HealthStatus = pair.ToCompare.HealthStatus;
                    pair.Actual.Temperature = pair.ToCompare.Temperature;
                });
            }
            else
            {
                actualHardDrives.Join(hardDrivesToCompare,
                         actualHD => new { actualHD.IndexNumber },
                         hdToCompare => new { hdToCompare.IndexNumber },
                         (actualHD, hdToCompare) => new { Actual = actualHD, ToCompare = hdToCompare }).ToList()
                .ForEach(pair =>
                {
                    pair.Actual.HealthStatus = pair.ToCompare.HealthStatus;
                    pair.Actual.Temperature = pair.ToCompare.Temperature;
                });
            }

            return actualHardDrives;
        }




        /// <summary>
        /// Compare the newly retrieved partitions with the actual ones and assign them the correct values
        /// </summary>
        /// <param name="actualPartitions"></param>
        /// <param name="partitionsToCompare"></param>
        /// <returns></returns>
        public static List<DiskPartition> CompareDiskPartitions(List<DiskPartition> actualPartitions, List<DiskPartition> partitionsToCompare)
        {
            // Update the state for all missing partitions on the monitored device
            if (actualPartitions.Count > partitionsToCompare.Count)
            {
                actualPartitions.Except(partitionsToCompare, new DiskPartitionComparer(p => new { p.IndexNumber })).ToList()
                    .ForEach(actualHD => actualHD.IsOnline = false);
            }
            else
            {
                partitionsToCompare.ForEach(hd => { hd.IsOnline = true; });
            }


            // Update the properties of the actual partitions from the monitored device
            actualPartitions.Join(partitionsToCompare,
                     actualPartition => new { actualPartition.IndexNumber },
                     partitionToCompare => new { partitionToCompare.IndexNumber },
                     (actualPartition, partitionToCompare) => new { Actual = actualPartition, ToCompare = partitionToCompare }).ToList()
            .ForEach(pair =>
            {
                pair.Actual.Size = pair.ToCompare.Size;
                pair.Actual.VolumeLetter = pair.ToCompare.VolumeLetter;
                pair.Actual.OperationalStatus = pair.ToCompare.OperationalStatus;
            });

            return actualPartitions;
        }


        /// <summary>
        /// Compare the newly retrieved volumes with the actual ones and assign them the correct values
        /// </summary>
        /// <param name="actualVolumes"></param>
        /// <param name="VolumesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<Volume> CompareVolumes(List<Volume> actualVolumes, List<Volume> VolumesToCompare, string deviceType)
        {
            // Update the state for all missing volumes on the monitored device
            if (actualVolumes.Count > VolumesToCompare.Count)
            {
                // Others devices don't have a letter assign to their volumes
                if (deviceType == "PhysicalDevice" || deviceType == "VirtualDevice")
                {
                    actualVolumes.Except(VolumesToCompare, new VolumeComparer(v => new { v.Letter, v.Name })).ToList()
                        .ForEach(actualVol => actualVol.IsOnline = false);
                }
                else
                {
                    actualVolumes.Except(VolumesToCompare, new VolumeComparer(v => new { v.Name })).ToList()
                        .ForEach(actualVol => actualVol.IsOnline = false);
                }
            }
            else
            {
                VolumesToCompare.ForEach(v => { v.IsOnline = true; });
            }


            // Update the properties of the actual volumes from the monitored device
            if (deviceType == "PhysicalDevice" || deviceType == "VirtualDevice")
            {
                actualVolumes.Join(VolumesToCompare,
                     actualVol => new { actualVol.Letter, actualVol.Name },
                     volToCompare => new { volToCompare.Letter, volToCompare.Name },
                     (actualVol, volToCompare) => new { Actual = actualVol, ToCompare = volToCompare }).ToList()
                .ForEach(pair =>
                {
                pair.Actual.Size = pair.ToCompare.Size;
                pair.Actual.RemainingSpace = pair.ToCompare.RemainingSpace;
                pair.Actual.HealthStatus = pair.ToCompare.HealthStatus;
                });
            }
            else
            {
                actualVolumes.Join(VolumesToCompare,
                     actualVol => new { actualVol.Name },
                     volToCompare => new { volToCompare.Name },
                     (actualVol, volToCompare) => new { Actual = actualVol, ToCompare = volToCompare }).ToList()
                .ForEach(pair =>
                {
                    pair.Actual.Size = pair.ToCompare.Size;
                    pair.Actual.RemainingSpace = pair.ToCompare.RemainingSpace;
                    pair.Actual.HealthStatus = pair.ToCompare.HealthStatus;
                });
            }

            return actualVolumes;
        }


        //public static List<StoragePool> CompareStoragePools(List<StoragePool> actualStoragePools, List<StoragePool> storagePoolsToCompare, string deviceType)
        //{
        //    foreach (StoragePool actualPool in actualStoragePools)
        //    {
        //        foreach (StoragePool poolToCompare in storagePoolsToCompare)
        //        {
        //            if (actualStoragePools.Count != storagePoolsToCompare.Count)
        //            {
        //                if (deviceType == "NAS")
        //                {
        //                    if (!(actualPool.Id == poolToCompare.Id && actualPool.Index == poolToCompare.Index))
        //                    {
        //                        actualPool.Size = poolToCompare.Size;
        //                        actualPool.RemainingSpace = poolToCompare.RemainingSpace;
        //                        actualPool.HealthStatus = poolToCompare.HealthStatus;
        //                    }
        //                }
        //                else
        //                {
        //                    // Others devices don't have a letter assign to their volumes
        //                    if (!(actualPool.Name == poolToCompare.Name))
        //                    {
        //                        actualPool.IsOnline = false;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                actualPool.IsOnline = true;
        //            }


        //        }
        //    }
        //    return actualStoragePools;
        //}


    }
}