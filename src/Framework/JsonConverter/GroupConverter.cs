using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class GroupConverter : BaseEntityConverter<Group>
    {
        public override Group NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref Group result, Dictionary<string, object> convertingContext)
        {
            switch (propertyName)
            {
                case "group_id":
                    result.group_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "group_name":
                    result.group_name = JsonReadUtility.ReadString(ref reader);
                    break;
                case "group_memo":
                    result.group_memo = JsonReadUtility.ReadString(ref reader);
                    break;
                case "group_create_time":
                    result.group_create_time = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "member_count":
                    result.member_count = JsonReadUtility.ReadInt32(ref reader);
                    break;
                case "max_member_count":
                    result.max_member_count = JsonReadUtility.ReadInt32(ref reader);
                    break;
                case "remark_name":
                    result.remark_name = JsonReadUtility.ReadString(ref reader);
                    break;
                case "avatar_url":
                    result.avatar_url = JsonReadUtility.ReadString(ref reader);
                    break;
                case "owner_id":
                    result.owner_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "is_top":
                    result.is_top = JsonReadUtility.ReadBoolean(ref reader);
                    break;
                case "shut_up_all_timestamp":
                    result.shut_up_all_timestamp = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "shut_up_me_timestamp":
                    result.shut_up_me_timestamp = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "is_freeze":
                    result.is_freeze = JsonReadUtility.ReadBoolean(ref reader);
                    break;
                case "active_member_count":
                    result.active_member_count = JsonReadUtility.ReadInt32(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, Group value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("group_id", value.group_id);
            writer.WriteString("group_name", value.group_name);
            writer.WriteString("group_memo", value.group_memo);
            writer.WriteNumber("group_create_time", value.group_create_time);
            writer.WriteNumber("member_count", value.member_count);
            writer.WriteNumber("max_member_count", value.max_member_count);
            writer.WriteString("remark_name", value.remark_name);
            writer.WriteString("avatar_url", value.avatar_url);
            writer.WriteNumber("owner_id", value.owner_id);
            writer.WriteBoolean("is_top", value.is_top);
            writer.WriteNumber("shut_up_all_timestamp", value.shut_up_all_timestamp);
            writer.WriteNumber("shut_up_me_timestamp", value.shut_up_me_timestamp);
            writer.WriteBoolean("is_freeze", value.is_freeze);
            writer.WriteNumber("active_member_count", value.active_member_count);
            writer.WriteEndObject();
        }
    }
}
