using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems.LogEvents;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WATCHER192.Shared.DeviceItems.Logs
{
    /// <summary>
    /// A real log representation from an operating system (Windows, Linux...)
    /// </summary>
    [JsonConverter(typeof(OSLogConverter))]
    public abstract class OSlog
    {
        public OSlog()
        {
            
        }

        public abstract string OSType { get; init; }
    }



    /// <summary>
    /// Check the OSLog jsonObject properties in order to convert the OSLog to it's inherited type
    /// </summary>
    public class OSLogConverter : JsonConverter<OSlog>
    {
        public override OSlog ReadJson(JsonReader reader, Type objectType, OSlog existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsLog windowsLog = new();
                serializer.Populate(jsonObject.CreateReader(), windowsLog);
                return windowsLog;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxLog linuxLog = new();
                serializer.Populate(jsonObject.CreateReader(), linuxLog);
                return linuxLog;

            }
            else
            {
                throw new NotImplementedException("Unknown Log type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSlog value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }

}
