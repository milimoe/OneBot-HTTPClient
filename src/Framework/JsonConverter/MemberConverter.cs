using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class MemberConverter : BaseEntityConverter<Member>
    {
        public override Member NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref Member result, Dictionary<string, object> convertingContext)
        {
            switch (propertyName)
            {
                case "group_id":
                    result.group_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "user_id":
                    result.user_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "nickname":
                    result.nickname = JsonReadUtility.ReadString(ref reader);
                    break;
                case "card":
                    result.card = JsonReadUtility.ReadString(ref reader);
                    break;
                case "card_or_nickname":
                    result.card_or_nickname = JsonReadUtility.ReadString(ref reader);
                    break;
                case "sex":
                    result.sex = JsonReadUtility.ReadString(ref reader);
                    break;
                case "age":
                    result.age = JsonReadUtility.ReadInt32(ref reader);
                    break;
                case "area":
                    result.area = JsonReadUtility.ReadString(ref reader);
                    break;
                case "join_time":
                    result.join_time = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "last_sent_time":
                    result.last_sent_time = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "level":
                    result.level = JsonReadUtility.ReadString(ref reader);
                    break;
                case "qq_level":
                    result.qq_level = JsonReadUtility.ReadInt32(ref reader);
                    break;
                case "role":
                    result.role = JsonReadUtility.ReadString(ref reader);
                    break;
                case "unfriendly":
                    result.unfriendly = JsonReadUtility.ReadBoolean(ref reader);
                    break;
                case "title":
                    result.title = JsonReadUtility.ReadString(ref reader);
                    break;
                case "title_expire_time":
                    result.title_expire_time = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "card_changeable":
                    result.card_changeable = JsonReadUtility.ReadBoolean(ref reader);
                    break;
                case "is_robot":
                    result.is_robot = JsonReadUtility.ReadBoolean(ref reader);
                    break;
                case "shut_up_timestamp":
                    result.shut_up_timestamp = JsonReadUtility.ReadInt64(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, Member value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("group_id", value.group_id);
            writer.WriteNumber("user_id", value.user_id);
            writer.WriteString("nickname", value.nickname);
            writer.WriteString("card", value.card);
            writer.WriteString("card_or_nickname", value.card_or_nickname);
            writer.WriteString("sex", value.sex);
            writer.WriteNumber("age", value.age);
            writer.WriteString("area", value.area);
            writer.WriteNumber("join_time", value.join_time);
            writer.WriteNumber("last_sent_time", value.last_sent_time);
            writer.WriteString("level", value.level);
            writer.WriteNumber("qq_level", value.qq_level);
            writer.WriteString("role", value.role);
            writer.WriteBoolean("unfriendly", value.unfriendly);
            writer.WriteString("title", value.title);
            writer.WriteNumber("title_expire_time", value.title_expire_time);
            writer.WriteBoolean("card_changeable", value.card_changeable);
            writer.WriteBoolean("is_robot", value.is_robot);
            writer.WriteNumber("shut_up_timestamp", value.shut_up_timestamp);
            writer.WriteEndObject();
        }
    }
}
