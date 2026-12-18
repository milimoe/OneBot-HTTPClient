using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class SenderConverter : BaseEntityConverter<Sender>
    {
        public override Sender NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref Sender result, Dictionary<string, object> convertingContext)
        {
            switch (propertyName)
            {
                case "user_id":
                    result.user_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "nickname":
                    result.nickname = JsonReadUtility.ReadString(ref reader);
                    break;
                case "card":
                    result.card = JsonReadUtility.ReadString(ref reader);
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
                case "level":
                    result.level = JsonReadUtility.ReadString(ref reader);
                    break;
                case "role":
                    result.role = JsonReadUtility.ReadString(ref reader);
                    break;
                case "title":
                    result.title = JsonReadUtility.ReadString(ref reader);
                    break;
                case "group_id":
                    result.group_id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, Sender value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("user_id", value.user_id);
            writer.WriteString("nickname", value.nickname);
            writer.WriteString("card", value.card);
            writer.WriteString("sex", value.sex);
            writer.WriteNumber("age", value.age);
            writer.WriteString("area", value.area);
            writer.WriteString("level", value.level);
            writer.WriteString("role", value.role);
            writer.WriteString("title", value.title);
            writer.WriteNumber("group_id", value.group_id);
            writer.WriteEndObject();
        }
    }
}
