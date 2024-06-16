using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs;
using WATCHER192.Shared.Notifications.NotificationConfigurations;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    /// <summary>
    /// A log configuration representation from a monitored log (this is not a real log representation from the Windows Event Viewer or Linux)
    /// The goal of a LogConfiguration is to store the data needed to the agent in order to detect the retrieval of a specific log in the OS
    /// </summary>
    [JsonConverter(typeof(OSLogConfigurationConverter))]
    public abstract class OSLogConfigurationDTO
    {
        public abstract string OSType { get; init; }
        public abstract string Label { get; set; }
        public abstract DateTime CreationDate { get; set; }
        public abstract List<NotificationConfiguration> NotificationConfigurations { get; set; }
    }



    /// <summary>
    /// Check the OSLogConfiguration jsonObject properties in order to convert the OSLogConfiguration to it's inherited type
    /// </summary>
    public class OSLogConfigurationConverter : JsonConverter<OSLogConfigurationDTO>
    {
        public override OSLogConfigurationDTO ReadJson(JsonReader reader, Type objectType, OSLogConfigurationDTO existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsLogConfigurationDTO windowsLogConfiguration = new();
                serializer.Populate(jsonObject.CreateReader(), windowsLogConfiguration);
                return windowsLogConfiguration;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxLogConfigurationDTO linuxLogConfiguration = new();
                serializer.Populate(jsonObject.CreateReader(), linuxLogConfiguration);
                return linuxLogConfiguration;

            }
            else
            {
                throw new NotImplementedException("Unknown LogConfiguration type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSLogConfigurationDTO value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }

}
