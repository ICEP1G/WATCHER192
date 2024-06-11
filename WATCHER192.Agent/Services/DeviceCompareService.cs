using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;

namespace WATCHER192.Agent.Services
{
    public static class DeviceCompareService
    {

        public static List<HardDrive> CompareHardDrive(List<HardDrive> hardDrivesToCompare, List<HardDrive> actualHardDrives)
        {
            if (hardDrivesToCompare.Count != actualHardDrives.Count)
            {
                var nonMatchingHardDrives = actualHardDrives.Where(hd1 => !hardDrivesToCompare.Any(hd2 => hd2.SerialNumber == hd1.SerialNumber && hd2.Model == hd1.Model))
                                .Union(hardDrivesToCompare.Where(hd2 => !actualHardDrives.Any(hd1 => hd1.SerialNumber == hd2.SerialNumber && hd1.Model == hd2.Model)))
                                .ToList();

                return nonMatchingHardDrives;

                //List<HardDrive> missingDrives = actualHardDrives.Except(hardDrivesToCompare).ToList();
                //var missingDrives = actualHardDrives.ExceptBy(hardDrivesToCompare, hd => hd.SerialNumber);
                //var missingDrives = actualHardDrives.Where(hd => !hardDrivesToCompare.Contains(hd.SerialNumber));
            }

            //// Use the ExceptBy() method with an anonymous type to compare the objects based on their Id and Name properties
            //var result = actualHardDrives.ExceptBy(hardDrivesToCompare, hd => new { hd.SerialNumber, hd.Model });

            //var result = actualHardDrives.ExceptBy(hardDrivesToCompare.Select(hd => hd.SerialNumber), hd => hd.SerialNumber);

            //foreach (HardDrive actualDrive in actualHardDrives)
            //{
            //    foreach (HardDrive driveToCompare in hardDrivesToCompare)
            //    {
            //        if (driveToCompare.SerialNumber == actualDrive.SerialNumber && driveToCompare.Model == actualDrive.Model)
            //        {

            //        }
            //    }
            //}

            return hardDrivesToCompare;

        }

    }
}
