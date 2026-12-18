using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Milimoe.OneBot.Framework.Utility
{
    /// <summary>
    /// 宽松的 JSON 读取工具：兼容 LuckylilliaBot / OneBot 11 中同一字段可能以字符串或数字上报的情况。
    /// </summary>
    public static class JsonReadUtility
    {
        public static long ReadInt64(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    if (reader.TryGetInt64(out long value)) return value;
                    if (reader.TryGetDouble(out double d)) return (long)d;
                    return 0;
                case JsonTokenType.String:
                    string text = reader.GetString() ?? "";
                    return long.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed) ? parsed : 0;
                case JsonTokenType.True:
                    return 1;
                case JsonTokenType.False:
                    return 0;
                default:
                    reader.Skip();
                    return 0;
            }
        }

        public static int ReadInt32(ref Utf8JsonReader reader)
        {
            long value = ReadInt64(ref reader);
            if (value > int.MaxValue) return int.MaxValue;
            if (value < int.MinValue) return int.MinValue;
            return (int)value;
        }

        public static string ReadString(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString() ?? "";
                case JsonTokenType.Number:
                    return Encoding.UTF8.GetString(reader.ValueSpan);
                case JsonTokenType.True:
                    return "true";
                case JsonTokenType.False:
                    return "false";
                default:
                    reader.Skip();
                    return "";
            }
        }

        public static bool ReadBoolean(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.True:
                    return true;
                case JsonTokenType.False:
                    return false;
                case JsonTokenType.Number:
                    return ReadInt64(ref reader) != 0;
                case JsonTokenType.String:
                    string text = reader.GetString() ?? "";
                    return bool.TryParse(text, out bool value) && value;
                default:
                    reader.Skip();
                    return false;
            }
        }

        public static string GetString(JsonElement element, string name, string defaultValue = "")
        {
            if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(name, out JsonElement property)) return defaultValue;
            return ElementToString(property, defaultValue);
        }

        public static string ElementToString(JsonElement element, string defaultValue = "")
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString() ?? defaultValue,
                JsonValueKind.Number => element.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => defaultValue
            };
        }

        public static long GetInt64(JsonElement element, string name, long defaultValue = 0)
        {
            if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(name, out JsonElement property)) return defaultValue;
            return ElementToInt64(property, defaultValue);
        }

        public static long ElementToInt64(JsonElement element, long defaultValue = 0)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Number:
                    if (element.TryGetInt64(out long value)) return value;
                    if (element.TryGetDouble(out double d)) return (long)d;
                    return defaultValue;
                case JsonValueKind.String:
                    return long.TryParse(element.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed) ? parsed : defaultValue;
                case JsonValueKind.True:
                    return 1;
                case JsonValueKind.False:
                    return 0;
                default:
                    return defaultValue;
            }
        }

        public static int GetInt32(JsonElement element, string name, int defaultValue = 0)
        {
            long value = GetInt64(element, name, defaultValue);
            if (value > int.MaxValue) return int.MaxValue;
            if (value < int.MinValue) return int.MinValue;
            return (int)value;
        }

        public static bool GetBoolean(JsonElement element, string name, bool defaultValue = false)
        {
            if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(name, out JsonElement property)) return defaultValue;
            return property.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number => property.TryGetInt64(out long v) && v != 0,
                JsonValueKind.String => bool.TryParse(property.GetString(), out bool v) && v,
                _ => defaultValue
            };
        }
    }
}
