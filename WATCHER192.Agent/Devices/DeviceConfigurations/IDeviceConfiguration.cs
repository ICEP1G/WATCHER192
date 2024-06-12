using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems;
using WATCHER192.Shared.DeviceItems.LogEvents;
using WATCHER192.Shared.DeviceItems.Updates;
using WATCHER192.Agent.Devices.DeviceConfigurations.NAS_DeviceConfigurations;

namespace WATCHER192.Agent.Devices.DeviceConfigurations
{
    [JsonConverter(typeof(IDeviceConfigurationConverter))]
    public interface IDeviceConfiguration
    {
        public abstract string DeviceDescription { get; set; }
    }


    /// <summary>
    /// Check the DeviceConfiguration jsonObject properties in order to convert the DeviceConfiguration to it's inherited type
    /// </summary>
    public class IDeviceConfigurationConverter : JsonConverter<IDeviceConfiguration>
    {
        public override IDeviceConfiguration ReadJson(JsonReader reader, Type objectType, IDeviceConfiguration existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("DeviceDescription") && jsonObject["DeviceDescription"].Value<string>() == "NAS_QNAP")
            {
                NAS_QNAP_Configuration qnapConfig = new();
                serializer.Populate(jsonObject.CreateReader(), qnapConfig);
                return qnapConfig;
            }
            else
            {
                throw new NotImplementedException("Unknown DeviceConfiguration type");
            }
        }

        public override void WriteJson(JsonWriter writer, IDeviceConfiguration value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }
}
