using Lextm.SharpSnmpLib;
using Lextm.SharpSnmpLib.Messaging;
using Lextm.SharpSnmpLib.Security;
using System.Net;
using System.Net.Http.Json;
using System.Xml;
using WATCHER192.Agent.DeviceItems;
using WATCHER192.Shared.Helpers;
using WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices.NAS_ResponseObjects;
using WATCHER192.Agent.Helpers;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;
using WATCHER192.Agent.Exceptions;


namespace WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices
{
    public class NAS_QNAP_StrategyService : INAS_StrategyService
    {
        // SNMP Configuration
        const string HARD_DRIVES_OID = "1.3.6.1.4.1.24681.1.3.11.1";
        const string POOLS_OID = "1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1";
        const string RAIDS_OID = "1.3.6.1.4.1.24681.1.4.1.1.1.2.1.2.1";
        const string VOLUMES_OID = "1.3.6.1.4.1.24681.1.2.17.1";

        protected readonly SnmpHelper _snmpHelper;
        protected readonly SnmpObjectParameter _snmpObjectParameter;

        // HTTP Configuration
        protected readonly string _httpAddress;
        protected string _sid;

        public NAS_QNAP_StrategyService(NAS_QNAP_Configuration nasConfig)
        {
            _snmpObjectParameter = CreateSnmpObjectParameter(nasConfig);
            _httpAddress = nasConfig.HttpAddress;
            _snmpHelper = new SnmpHelper();

            LoginToQNAP(_httpAddress, nasConfig.UserName, nasConfig.Password);
        }


        /// <summary>
        /// Create the configuration object which will be passed in each SNMP request
        /// </summary>
        /// <param name="nasConfig"></param>
        /// <returns></returns>
        private SnmpObjectParameter CreateSnmpObjectParameter(NAS_QNAP_Configuration nasConfig)
        {
            Discovery discovery = Messenger.GetNextDiscovery(SnmpType.GetBulkRequestPdu);
            try
            {
                ReportMessage report = discovery.GetResponse(10000, new IPEndPoint(IPAddress.Parse(nasConfig.SnmpIpAddress), nasConfig.SnmpPort));
                var auth = new SHA1AuthenticationProvider(new OctetString(nasConfig.SnmpPassword));
                var priv = new DESPrivacyProvider(new OctetString(nasConfig.SnmpPrivPassword), auth);
                var community = new OctetString(nasConfig.SnmpCommunity);

                SnmpObjectParameter snmpParam = new(priv, community, nasConfig.SnmpIpAddress, nasConfig.SnmpPort, report);
                return snmpParam;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }


        /// <summary>
        /// Login into the Qnap API by http protocol and parse the XML response to retrieve the SID (session ID) in order to use it as a token
        /// </summary>
        /// <param name="httpAddress"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        public virtual void LoginToQNAP(string httpAddress, string username, string password)
        {
            string url = $"{httpAddress}/cgi-bin/authLogin.cgi?user={username}&pwd={password}";
            string sid = string.Empty;

            HttpClient httpClient = new();
            HttpResponseMessage response = httpClient.GetAsync(url).Result;
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Impossible to connect : " + response.ReasonPhrase);
            }
            else
            {
                string xmlResponse = response.Content.ReadAsStringAsync().Result;
                XmlDocument xmlDocument = new();
                xmlDocument.LoadXml(xmlResponse);
                XmlNode root = xmlDocument.DocumentElement;
                XmlNode node = root?.SelectSingleNode("authPassed");
                if (node?.FirstChild?.Value == "0")
                {
                    Console.WriteLine("Wrong credentials : ");
                }
                else
                {
                    sid = root?.SelectSingleNode("authSid")?.FirstChild?.Value;
                }

                _sid = sid;
            }
        }


        /// <summary>
        /// Get all informations for each NAS storage pool which contain the hard drives, volumes and RAID configuration
        /// </summary>
        /// <returns></returns>
        public virtual async Task<List<StoragePool>> GetStoragePoolsInfo()
        {
            Task<List<NAS_QNAP_VolumeConfiguration>> volumesConfigurationsTask = Task.Run(() => GetVolumesConfigurationsInfos());
            Task<List<HardDrive>> hardDrivesTask = Task.Run(() => GetHardDrivesInfo());

            List<Variable> poolResult = _snmpHelper.SnmpBulkRequest(_snmpObjectParameter, POOLS_OID);
            if (poolResult is null) throw new DeviceMonitoringRetrievalException("Impossible to connect to the QNAP NAS with the SNMP protocol");

            // We need to search for the total number of pool in order to delimit the next loop
            int poolCount = poolResult
                .Where(r => r.Id.ToString().StartsWith("1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.1."))
                .Select(r => int.Parse(r.Id.ToString().Split('.')[^1]))
                .Distinct()
                .Count();

            // Retrieve all the storage pools from the NAS
            List<StoragePool> storagePools = new();
            for (int i = 1; i <= poolCount; i++)
            {
                StoragePool pool = new()
                {
                    Id = int.TryParse(poolResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.2.{i}").Data.ToString(), out int id) ? id: default,
                    Index = int.TryParse(poolResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.1.{i}").Data.ToString(), out int index) ? index : default,
                    Size = GeneralHelper.ConvertByteToGB(poolResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.3.{i}").Data.ToString()),
                    RemainingSpace = GeneralHelper.ConvertByteToGB(poolResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.4.{i}").Data.ToString()),
                    //HealthStatus = (int.TryParse(poolResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.4.{i}").Data.ToString(), out int status) ? status : default) >= 0 ? "Healthy" : "Degraded",
                };
                storagePools.Add(pool);
            }

            // Waiting for all Task to finished in order to have all the informations we need
            await Task.WhenAll(volumesConfigurationsTask, hardDrivesTask);
            List<NAS_QNAP_VolumeConfiguration> volumesConfigurations = volumesConfigurationsTask.Result;
            List<HardDrive> hardDrives = hardDrivesTask.Result;

            // Feed the storagePools with the remaining missing infos
            foreach (StoragePool storagePool in storagePools)
            {
                List<Volume> volumes = new();
                // Retrieve the volume from the request
                var volumesConfigs = volumesConfigurations.Where(vc => vc.pool_id == storagePool.Id).ToList();
                foreach (var volumeConfig in volumesConfigs)
                {
                    Volume volume = new()
                    {
                        Name = volumeConfig.volume_name,
                        Size = volumeConfig.capacity,
                        RemainingSpace = volumeConfig.free_size,
                        RAIDHealthStatus = GetVolumeHealthStatus(volumeConfig.volume_status)
                    };
                    volumes.Add(volume);

                    // There is only one RAIDController possible by pool so we need a condition in order to filter doublons
                    if (storagePool.RAIDController is null)
                    {
                        int[] diskList = volumeConfig.raid_disk_list.Split(' ').Select(int.Parse).ToArray();
                        RAIDController storageGroupController = new()
                        {
                            RAIDLevel = volumeConfig.raid_level,
                            RAIDDiskCount = volumeConfig.raid_disk_cnt,
                            RAIDCorrespondingDiskList = diskList
                        };
                        storagePool.RAIDController = storageGroupController;
                    }

                    // There is only one StoragePool possible by volumeConfig so we need a condition in order to filter doublons
                    if (storagePool.RAIDHealthStatus is null)
                    {
                        storagePool.RAIDHealthStatus = GetStoragePoolHealthStatus(volumeConfig.pool_status);
                    }
                    if (storagePool.Name is null)
                    {
                        storagePool.Name = volumeConfig.pool_name;
                    }
                }
                // Link the HardDrives from the whole NAS to it's corresponding pool
                storagePool.HardDrives = hardDrives.Where(hd => storagePool.RAIDController.RAIDCorrespondingDiskList.Contains(hd.IndexNumber)).ToList();
                storagePool.Volumes = volumes;
            }

            return storagePools;
        }


        /// <summary>
        /// Get all HardDrives from the NAS using SNMP protocol
        /// </summary>
        /// <returns></returns>
        public virtual List<HardDrive> GetHardDrivesInfo()
        {
            List<Variable> result = _snmpHelper.SnmpBulkRequest(_snmpObjectParameter, HARD_DRIVES_OID);
            if (result is null) throw new DeviceMonitoringRetrievalException("Impossible to connect to the QNAP NAS with the SNMP protocol");

            // We need to search for the total number of disk in order to delimit the next loop
            int diskCount = result
                .Where(r => r.Id.ToString().StartsWith("1.3.6.1.4.1.24681.1.3.11.1.1."))
                .Select(r => int.Parse(r.Id.ToString().Split('.')[^1]))
                .Distinct()
                .Count();

            List<HardDrive> hardDrives = new();
            for (int i = 1; i <= diskCount; i++)
            {
                // If there is a disk in the bay we create a HardDrive object
                if (int.Parse(result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.4.{i}").Data.ToString()) != -5)
                {
                    HardDrive hardDrive = new()
                    {
                        IndexNumber = int.TryParse(result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.1.{i}").Data.ToString(), out int index) ? index : default,
                        Type = GetHardDriveType(result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.2.{i}").Data.ToString()),
                        Temperature = result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.3.{i}").Data.ToString(),
                        Model = result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.5.{i}").Data.ToString(),
                        Size = GeneralHelper.ConvertByteToGB(result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.6.{i}").Data.ToString()),
                        HealthStatus = GetHardDriveHealthStatus(result.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.3.11.1.7.{i}").Data.ToString())
                    };
                    hardDrives.Add(hardDrive);
                }
            }

            return hardDrives;
        }


        /// <summary>
        /// A VolumeConfiguration is a representation of a volume on the NAS with additionnals informations about the corresponding POOL and RAID configuration
        /// </summary>
        /// <returns></returns>
        public virtual List<NAS_QNAP_VolumeConfiguration> GetVolumesConfigurationsInfos()
        {
            string httpUrl = $"{_httpAddress}/cgi-bin/filemanager/utilRequest.cgi?func=get_tree&hidden_file=0&is_iso=0&node=vol_root&sid={_sid}&recycle=0&check_acl=0";

            HttpClient httpClient = new();
            HttpResponseMessage response = httpClient.GetAsync(httpUrl).Result;
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Impossible to connect to the NAS");
            }

            List<NAS_QNAP_VolumeConfiguration> volumesConfigs = response.Content.ReadFromJsonAsync<List<NAS_QNAP_VolumeConfiguration>>().Result;
            
            return volumesConfigs;
        }


        private string GetHardDriveType(string typeToFind)
        {
            if (typeToFind.Contains("HDD"))
            {
                return "HDD";
            }
            else if (typeToFind.Contains("SSD"))
            {
                return "SSD";
            }
            else
            {
                return null;
            }
        }

        private string GetHardDriveHealthStatus(string originalNASHealthStatus)
        {
            string w192HealthStatus = originalNASHealthStatus switch
            {
                "GOOD" => "Good",
                "WARNING" => "Warning",
                "ABNORMAL" => "Predictive Failure",
                "ERROR" => "Failed",
                _ => "Unknown"
            };
            return w192HealthStatus;
        }

        private string GetVolumeHealthStatus(int numberStatus)
        {
            string resultStatus = numberStatus switch
            {
                0 => "Good",
                -2 => "Failed",
                -7 => "Degraded",
                _ => "Unknown"
            };
            return resultStatus;
        }

        private string GetStoragePoolHealthStatus(int numberStatus)
        {
            switch (numberStatus)
            {
                case 0:
                    return "Good";
                case -1:
                    return "Degraded";
                case <= -3:
                    return "Failed";
                default:
                    return "Unknown";
            }
        }




        //-----------------------------------------------------------------------------------------------
        //----------------------------------------Unused methods-----------------------------------------
        //-----------------------------------------------------------------------------------------------

        /// <summary>
        /// [UNUSED] Get All the StorageGroupController (RAID Configuration) from the NAS
        /// </summary>
        /// <returns></returns>
        //public virtual List<StorageGroupController> GetStorageGroupControllersInfo()
        //{
        //    List<Variable> raidResult = _snmpHelper.SnmpBulkRequest(_snmpObjectParameter, RAIDS_OID);

        //    // We need to search for the total number of raid in order to delimit the next loop
        //    int raidCount = raidResult
        //        .Where(r => r.Id.ToString().StartsWith("1.3.6.1.4.1.24681.1.4.1.1.1.2.1.2.1.1."))
        //        .Select(r => int.Parse(r.Id.ToString().Split('.')[^1]))
        //        .Distinct()
        //        .Count();

        //    List<StorageGroupController> storageGroupControllers = new();
        //    for (int i = 1; i <= raidCount; i++)
        //    {
        //        StorageGroupController storageGroup = new()
        //        {

        //            Id = int.TryParse(raidResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.2.{i}").Data.ToString(), out int id) ? id : default,
        //            RAIDLevel = int.TryParse(raidResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.4.{i}").Data.ToString(), out int level) ? level : default,
        //            HealthStatus = raidResult.FirstOrDefault(r => r.Id.ToString() == $"1.3.6.1.4.1.24681.1.4.1.1.1.2.2.2.1.5.{i}").Data.ToString()
        //        };
        //        storageGroupControllers.Add(storageGroup);
        //    }

        //    return storageGroupControllers;
        //}


        private string GetHardDriveStatus(int numberStatus)
        {
            string resultStatus = numberStatus switch
            {
                0 => "ready",
                -5 => "noDisk",
                -6 => "invalid",
                -9 => "rwError",
                _ => "unknown"
            };
            return resultStatus;
        }


        private string GetHardDriveSMARTInfoStatus(int numberStatus)
        {
            string resultStatus = numberStatus switch
            {
                0 => "Good",
                1 => "Warning",
                2 => "Predictive Failure",
                -1 => "Failed",
                _ => "Unknown"
            };
            return resultStatus;
        }




        // Was used to get the volumeName when using SNMP (Obsolete since we get all the infos we want from HTTP API)
        //private string GetVolumeName(string volumeDescription)
        //{
        //    string cleanedString = volumeDescription.Trim('[', ']');
        //    string[] splittedString = cleanedString.Split(',');

        //    string volume = splittedString.FirstOrDefault(p => p.StartsWith("Volume "))?.Replace("Volume ", string.Empty);
        //    string pool = splittedString.FirstOrDefault(p => p.StartsWith(" Pool "))?.Replace("Pool ", string.Empty).Trim();

        //    return volume;
        //}

        //private string GetHardDriveSMARTInfoStatus(int numberStatus)
        //{
        //    string resultStatus = numberStatus switch
        //    {
        //        0 => "good",
        //        1 => "warning",
        //        2 => "abnormal",
        //        -1 => "error",
        //        _ => "unknown"
        //    };
        //    return resultStatus;
        //}

        //private string GetStoragePoolStatus(int numberStatus)
        //{
        //    string resultStatus = numberStatus switch
        //    {
        //        0 => "ready",
        //        1 => "ENABLE_QTIER",
        //        2 => "SED_LOCKING",
        //        3 => "SED_UNLOCKING",
        //        -1 => "Warning",
        //        -2 => "Not ready",
        //        -3 => "Error",
        //        -4 => "Removing",
        //        -5 => "Detaching",
        //        -6 => "SED_LOCKED",
        //        -9 => "rwError",
        //        _ => "Unknown"
        //    };
        //    return resultStatus;
        //}

        // StoragePoolStatus :
        // Ready AND Degraded
        // Warning (-1) AND Degraded
        // Warning (-1) AND Rebuilding
        // Warning (-1) AND Read-Only

    }
}
