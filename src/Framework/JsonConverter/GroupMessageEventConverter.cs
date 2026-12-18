using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Event;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class GroupMessageEventConverter : BaseEntityConverter<GroupMessageEvent>
    {
        public override GroupMessageEvent NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref GroupMessageEvent result, Dictionary<string, object> convertingContext)
        {
            switch (propertyName)
            {
                case "time":
                    result.time = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "self_id":
                    result.self_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "post_type":
                    result.post_type = JsonReadUtility.ReadString(ref reader);
                    break;
                case "message_type":
                    result.message_type = JsonReadUtility.ReadString(ref reader);
                    result.post_sub_type = result.message_type;
                    break;
                case "sub_type":
                    result.sub_type = JsonReadUtility.ReadString(ref reader);
                    break;
                case "message_id":
                    result.message_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "message_seq":
                    result.message_seq = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "group_id":
                    result.group_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "user_id":
                    result.user_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "real_id":
                    result.real_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "anonymous":
                    result.anonymous = JsonSerializer.Deserialize<Anonymous>(ref reader, options) ?? new();
                    break;
                case "message":
                    result.message = MessageParser.Read(ref reader, options);
                    break;
                case "message_format":
                    result.message_format = JsonReadUtility.ReadString(ref reader);
                    break;
                case "raw_message":
                    result.raw_message = JsonReadUtility.ReadString(ref reader);
                    break;
                case "font":
                    result.font = JsonReadUtility.ReadInt32(ref reader);
                    break;
                case "sender":
                    result.sender = JsonSerializer.Deserialize<Sender>(ref reader, options) ?? new();
                    break;
                case "target_id":
                    result.target_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "temp_source":
                    result.temp_source = JsonReadUtility.ReadInt64(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, GroupMessageEvent value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("time", value.time);
            writer.WriteNumber("self_id", value.self_id);
            writer.WriteString("post_type", value.post_type);
            writer.WriteString("message_type", value.message_type);
            writer.WriteString("sub_type", value.sub_type);
            writer.WriteNumber("message_id", value.message_id);
            writer.WriteNumber("message_seq", value.message_seq);
            writer.WriteNumber("real_id", value.real_id);
            writer.WriteNumber("group_id", value.group_id);
            writer.WriteNumber("user_id", value.user_id);
            writer.WritePropertyName("anonymous");
            JsonSerializer.Serialize(writer, value.anonymous, options);
            writer.WritePropertyName("message");
            JsonSerializer.Serialize(writer, value.message, options);
            writer.WriteString("message_format", value.message_format);
            writer.WriteString("raw_message", value.raw_message);
            writer.WriteNumber("font", value.font);
            writer.WritePropertyName("sender");
            JsonSerializer.Serialize(writer, value.sender, options);
            writer.WriteNumber("target_id", value.target_id);
            writer.WriteNumber("temp_source", value.temp_source);
            writer.WriteEndObject();
        }
    }
}
