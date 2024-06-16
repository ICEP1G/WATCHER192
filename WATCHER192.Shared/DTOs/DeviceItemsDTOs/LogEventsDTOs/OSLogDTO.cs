using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.LogEventsDTOs
{
    /// <summary>
    /// A real log representation from an operating system (Windows, Linux...)
    /// </summary>
    [JsonConverter(typeof(OSLogConverter))]
    public abstract class OSLogDTO
    {
        public OSLogDTO()
        {

        }

        public abstract string OSType { get; init; }
    }



    /// <summary>
    /// Check the OSLog jsonObject properties in order to convert the OSLog to it's inherited type
    /// </summary>
    public class OSLogConverter : JsonConverter<OSLogDTO>
    {
        public override OSLogDTO ReadJson(JsonReader reader, Type objectType, OSLogDTO existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsLogDTO windowsLog = new();
                serializer.Populate(jsonObject.CreateReader(), windowsLog);
                return windowsLog;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxLogDTO linuxLog = new();
                serializer.Populate(jsonObject.CreateReader(), linuxLog);
                return linuxLog;

            }
            else
            {
                throw new NotImplementedException("Unknown Log type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSLogDTO value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }

}
