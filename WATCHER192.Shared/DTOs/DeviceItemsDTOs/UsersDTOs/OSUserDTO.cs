using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DTOs;

namespace WATCHER192.Shared.DTOs.DeviceItemsDTOs.UsersDTOs
{
    [JsonConverter(typeof(OSUserConverter))]
    public abstract class OSUserDTO
    {
        public OSUserDTO()
        {
        }

        public abstract string OSType { get; init; }

    }


    /// <summary>
    /// Check the OSUser jsonObject properties in order to convert the OSUser to it's inherited type
    /// </summary>
    public class OSUserConverter : JsonConverter<OSUserDTO>
    {
        public override OSUserDTO ReadJson(JsonReader reader, Type objectType, OSUserDTO existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Windows")
            {
                WindowsUserDTO windowsUser = new();
                serializer.Populate(jsonObject.CreateReader(), windowsUser);
                return windowsUser;
            }
            else if (jsonObject.ContainsKey("OSType") && jsonObject["OSType"].Value<string>() == "Linux")
            {
                LinuxUserDTO linuxUser = new();
                serializer.Populate(jsonObject.CreateReader(), linuxUser);
                return linuxUser;

            }
            else
            {
                throw new NotImplementedException("Unknown User type");
            }
        }

        public override void WriteJson(JsonWriter writer, OSUserDTO value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }

}
