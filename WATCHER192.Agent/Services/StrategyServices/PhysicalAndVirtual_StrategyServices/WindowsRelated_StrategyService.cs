using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Agent.DeviceItems.Logs;
using WATCHER192.Agent.DeviceItems.Updates;
using WATCHER192.Agent.DeviceItems.Users;

namespace WATCHER192.Agent.Services.StrategyServices.PhysicalAndVirtual_StrategyServices
{
    /// <summary>
    /// Represent a device which use Windows as Operating System.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public class WindowsRelated_StrategyService : IOSRelated_StrategyService
    {

        public virtual List<HardDrive> GetHardDrivesInfo()
        {
            //List<HardDrive> hardDrives = new();
            //HardDrive hardDrive = new(0, 280.20f, "CRITICAL");
            //HardDrive hardDrive2 = new(1, 162.40f, "WARNING");

            //hardDrives.Add(hardDrive);
            //hardDrives.Add(hardDrive2);

            //return hardDrives;
            throw new NotImplementedException();
        }

        public List<DiskPartition> GetDiskPartitionsInfo()
        {
            throw new NotImplementedException();
        }

        public List<Volume> GetVolumesinfo()
        {
            throw new NotImplementedException();
        }


        public virtual string GetCPUInfo()
        {
            throw new NotImplementedException();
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

        public virtual List<OSlog> GetLogsInfo()
        {
            throw new NotImplementedException();
        }

        public virtual List<OSUpdate> GetUpdatesInfo()
        {
            throw new NotImplementedException();
        }


    }
}
