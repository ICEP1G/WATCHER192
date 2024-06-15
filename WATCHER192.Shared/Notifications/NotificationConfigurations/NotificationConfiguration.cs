using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Shared.DeviceItems.Users;

namespace WATCHER192.Shared.Notifications.NotificationConfigurations
{
    /// <summary>
    /// Represent the data configured by the user in order for the agent to inform the API which type of notification it need to send
    /// </summary>
    [JsonConverter(typeof(NotificationConfigurationConverter))]
    public abstract class NotificationConfiguration
    {
        public abstract string NotificationType { get; init; }
        public abstract string NotificationSeverity { get; set; }
        public abstract bool EnableApplicationNotification { get; set; }
        public abstract bool EnablePushNotification { get; set; }
        public abstract bool EnableEmailNotification { get; set; }
    }


    /// <summary>
    /// Check the NotificationConfiguration jsonObject property in order to convert the NotificationConfiguration to it's inherited type
    /// </summary>
    public class NotificationConfigurationConverter : JsonConverter<NotificationConfiguration>
    {
        public override NotificationConfiguration ReadJson(JsonReader reader, Type objectType, NotificationConfiguration existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            if (jsonObject.ContainsKey("NotificationType"))
            {
                switch (jsonObject["NotificationType"].Value<string>())
                {
                    case "HealthStatus":
                        HealthStatus_NotificationConfiguration healthStatusNotif = new();
                        serializer.Populate(jsonObject.CreateReader(), healthStatusNotif);
                        return healthStatusNotif;
                    case "RAIDHealthStatus":
                        RAIDHealthStatus_NotificationConfiguration raidHealthStatusNotif = new();
                        serializer.Populate(jsonObject.CreateReader(), raidHealthStatusNotif);
                        return raidHealthStatusNotif;
                    case "State":
                        State_NotificationConfiguration stateNotif = new();
                        serializer.Populate(jsonObject.CreateReader(), stateNotif);
                        return stateNotif;
                    case "RemainingSpace":
                        RemainingSpace_NotificationConfiguration remainingSpaceNotif = new();
                        serializer.Populate(jsonObject.CreateReader(), remainingSpaceNotif);
                        return remainingSpaceNotif;
                    case "DetectedLog":
                        DetectedLog_NotificationConfiguration detectedLogNotif = new();
                        serializer.Populate(jsonObject.CreateReader(), detectedLogNotif);
                        return detectedLogNotif;
                    default:
                        throw new NotImplementedException("Unknown notification configuration type");
                }
            }
            throw new NotImplementedException("Unknown notification configuration type");
        }

        public override void WriteJson(JsonWriter writer, NotificationConfiguration value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanWrite => false;
    }

}
