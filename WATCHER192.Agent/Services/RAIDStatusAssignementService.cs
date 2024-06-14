using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Services
{
    public static class RAIDStatusAssignementService
    {

        public static void AssignRAIDHealthStatusToStoragePool(List<StoragePool> storagePools)
        {
            foreach (var pool in storagePools)
            {
                RAIDController raidController = pool.RAIDController;
                List<HardDrive> onlineHardDrives = pool.HardDrives.Where(hd => hd.IsOnline == true).ToList();
                switch (raidController.RAIDLevel)
                {
                    case 0:
                        // RAID 0 doesn't have data redundancy so it will be failed even if one disk is missing
                        if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Failed";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 1:
                        // RAID 1 can tolerate the loss of one disk before considered as failed
                        if (onlineHardDrives.Count < pool.RAIDController.RAIDDiskCount - 1)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 5:
                        // RAID 5 can tolerate the loss of one disk before considered as failed
                        if (onlineHardDrives.Count < pool.RAIDController.RAIDDiskCount - 1)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 6:
                        // RAID 6 can tolerate the loss of two disks before considered as failed
                        if (onlineHardDrives.Count < pool.RAIDController.RAIDDiskCount - 2)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 10:
                        // RAID 10 can tolerate the loss of two disks before considered as failed
                        if (onlineHardDrives.Count < pool.RAIDController.RAIDDiskCount - 2)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 50:
                        // RAID 50 can tolerate the loss of 1/6 of the disks before considered as failed
                        int minRAID50RequiredDisks = pool.RAIDController.RAIDDiskCount - (pool.RAIDController.RAIDDiskCount / 6);
                        if (onlineHardDrives.Count < minRAID50RequiredDisks)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    case 60:
                        // RAID 60 can tolerate the loss of 1/4 of the disks before considered as failed
                        int minRAID60RequiredDisks = pool.RAIDController.RAIDDiskCount - (pool.RAIDController.RAIDDiskCount / 4);
                        if (onlineHardDrives.Count < minRAID60RequiredDisks)
                            raidController.RAIDHealthStatus = "Failed";
                        else if (onlineHardDrives.Count < raidController.RAIDDiskCount)
                            raidController.RAIDHealthStatus = "Degraded";
                        else
                            raidController.RAIDHealthStatus = "Good";
                        break;
                    default:
                        break;
                }

            }
        }


    }
}
