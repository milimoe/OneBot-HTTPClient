using System.Text.Json;
using Milimoe.FunGame.Core.Library.Common.Architecture;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class AnonymousConverter : BaseEntityConverter<Anonymous>
    {
        public override Anonymous NewInstance()
        {
            return new();
        }

        public override void ReadPropertyName(ref Utf8JsonReader reader, string propertyName, JsonSerializerOptions options, ref Anonymous result, Dictionary<string, object> convertingContext)
        {
            switch (propertyName)
            {
                case "id":
                    result.id = JsonReadUtility.ReadInt64(ref reader);
                    break;
                case "name":
                    result.name = JsonReadUtility.ReadString(ref reader);
                    break;
                case "flag":
                    result.flag = JsonReadUtility.ReadString(ref reader);
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        public override void Write(Utf8JsonWriter writer, Anonymous value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("id", value.id);
            writer.WriteString("name", value.name);
            writer.WriteString("flag", value.flag);
            writer.WriteEndObject();
        }
    }
}
