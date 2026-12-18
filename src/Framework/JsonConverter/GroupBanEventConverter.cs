using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Event;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class GroupBanEventConverter : BaseEntityConverter<GroupBanEvent>
    {
        public override GroupBanEvent NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref GroupBanEvent result, Dictionary<string, object> convertingContext)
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
                case "notice_type":
                    result.notice_type = JsonReadUtility.ReadString(ref reader);
                    result.post_sub_type = result.notice_type;
                    break;
                case "sub_type":
                    result.sub_type = JsonReadUtility.ReadString(ref reader);
                    break;
                case "group_id":
                    result.group_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "operator_id":
                    result.operator_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "user_id":
                    result.user_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "duration":
                    result.duration = JsonReadUtility.ReadInt64(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, GroupBanEvent value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("time", value.time);
            writer.WriteNumber("self_id", value.self_id);
            writer.WriteString("post_type", value.post_type);
            writer.WriteString("notice_type", value.notice_type);
            writer.WriteString("sub_type", value.sub_type);
            writer.WriteNumber("group_id", value.group_id);
            writer.WriteNumber("operator_id", value.operator_id);
            writer.WriteNumber("user_id", value.user_id);
            writer.WriteNumber("duration", value.duration);
            writer.WriteEndObject();
        }
    }
}
