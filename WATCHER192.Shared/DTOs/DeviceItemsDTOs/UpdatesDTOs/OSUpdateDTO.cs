using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UpdatesDTOs
{
    [JsonConverter(typeof(OSUpdateConverter))]
    public abstract class OSUpdateDTO
    {
        public OSUpdateDTO()
        {
        }

        public abstract string OSType { get; init; }
    }


    /// <summary>
    /// Check the OSUpdate jsonObject properties in order to convert the OSUpdate to it's inherited type
    /// </summary>
    public class OSUpdateConverter : JsonConverter<OSUpdateDTO>
    {
        public override OSUpdateDTO ReadJson(JsonReader reader, Type objectType, OSUpdateDTO existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsUpdateDTO windowsUpdate = new();
                serializer.Populate(jsonObject.CreateReader(), windowsUpdate);
                return windowsUpdate;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxUpdateDTO linuxUpdate = new();
                serializer.Populate(jsonObject.CreateReader(), linuxUpdate);
                return linuxUpdate;

            }
            else
            {
                throw new NotImplementedException("Unknown Update type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSUpdateDTO value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }
}
