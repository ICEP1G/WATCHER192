using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Logs;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Shared.DeviceItems.Updates
{
    [JsonConverter(typeof(OSUpdateConverter))]
    public abstract class OSUpdate
    {
        public OSUpdate()
        {
        }

        public abstract string OSType { get; init; }
    }


    /// <summary>
    /// Check the OSUpdate jsonObject properties in order to convert the OSUpdate to it's inherited type
    /// </summary>
    public class OSUpdateConverter : JsonConverter<OSUpdate>
    {
        public override OSUpdate ReadJson(JsonReader reader, Type objectType, OSUpdate existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsUpdate windowsUpdate = new();
                serializer.Populate(jsonObject.CreateReader(), windowsUpdate);
                return windowsUpdate;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxUpdate linuxUpdate = new();
                serializer.Populate(jsonObject.CreateReader(), linuxUpdate);
                return linuxUpdate;

            }
            else
            {
                throw new NotImplementedException("Unknown Update type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSUpdate value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }
}
