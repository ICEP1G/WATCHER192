using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Helpers
{
    public static class HardwareHelper
    {

        // MSFT_PhysicalDisk
        public static string GetMSFT_PhysicalDisk_HealthStatus(int number)
        {
            string resultStatus = number switch
            {
                0 => "Healthy",
                1 => "Warning",
                2 => "UnHealthy",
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
