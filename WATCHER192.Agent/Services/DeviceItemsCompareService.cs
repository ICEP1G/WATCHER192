using WATCHER192.Agent.EqualityComparer;
using WATCHER192.Agent.DeviceItems;

namespace WATCHER192.Agent.Services
{
    /// <summary>
    /// A static service which allow to compare two equivalent lists of elements from the same device and update some properties from the original list
    /// </summary>
    public static class DeviceItemsCompareService
    {

        /// <summary>
        /// Assign the correct state (Online/Offline) to all the monitored hard drives of a given device
        /// </summary>
        /// <param name="actualHardDrives"></param>
        /// <param name="hardDrivesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<HardDrive> AssignHardDrivesState(List<HardDrive> actualHardDrives, List<HardDrive> hardDrivesToCompare, string deviceType)
        {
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
                actualHardDrives.ForEach(hd => { hd.IsOnline = true; });
            }

            return actualHardDrives;
        }


        /// <summary>
        /// Assign the correct state (Online/Offline) to all the monitored partitions of a given device
        /// </summary>
        /// <param name="actualPartitions"></param>
        /// <param name="partitionsToCompare"></param>
        /// <returns></returns>
        public static List<DiskPartition> AssignDiskPartitionsState(List<DiskPartition> actualPartitions, List<DiskPartition> partitionsToCompare)
        {
            if (actualPartitions.Count > partitionsToCompare.Count)
            {
                actualPartitions.Except(partitionsToCompare, new DiskPartitionComparer(p => new { p.IndexNumber })).ToList()
                    .ForEach(actualHD => actualHD.IsOnline = false);
            }
            else
            {
                actualPartitions.ForEach(hd => { hd.IsOnline = true; });
            }

            return actualPartitions;
        }


        /// <summary>
        /// Assign the correct state (Online/Offline) to all the monitored volumes of a given device
        /// </summary>
        /// <param name="actualVolumes"></param>
        /// <param name="VolumesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<Volume> AssignVolumesState(List<Volume> actualVolumes, List<Volume> VolumesToCompare, string deviceType)
        {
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
                actualVolumes.ForEach(v => { v.IsOnline = true; });
            }

            return actualVolumes;
        }


        /// <summary>
        /// Assign all remaining hard drives properties from the newly retrieved list to the actual one for a given device
        /// </summary>
        /// <param name="actualHardDrives"></param>
        /// <param name="hardDrivesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<HardDrive> AssignHardDrivesProperties(List<HardDrive> actualHardDrives, List<HardDrive> hardDrivesToCompare, string deviceType)
        {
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
        /// Assign all remaining partitions properties from the newly retrieved list to the actual one for a given device
        /// </summary>
        /// <param name="actualPartitions"></param>
        /// <param name="partitionsToCompare"></param>
        /// <returns></returns>
        public static List<DiskPartition> AssignDiskPartitionsProperties(List<DiskPartition> actualPartitions, List<DiskPartition> partitionsToCompare)
        {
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
        /// Assign all remaining volumes properties from the newly retrieved list to the actual one for a given device
        /// </summary>
        /// <param name="actualVolumes"></param>
        /// <param name="VolumesToCompare"></param>
        /// <param name="deviceType"></param>
        /// <returns></returns>
        public static List<Volume> AssignVolumesProperties(List<Volume> actualVolumes, List<Volume> VolumesToCompare, string deviceType)
        {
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



    }
}