using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Milimoe.OneBot.Framework.Interface;
using Milimoe.OneBot.Framework.JsonConverter;
using Milimoe.OneBot.Model.Message;

namespace Milimoe.OneBot.Framework.Utility
{
    /// <summary>
    /// 消息事件中 message 字段解析：同时支持 LuckylilliaBot 的 array（消息段数组）与 string（CQ 码）两种格式。
    /// </summary>
    public static class MessageParser
    {
        private static readonly Regex CQCodeRegex = new(@"\[CQ:([^,\]]+)((?:,[^\]]*)?)\]", RegexOptions.Compiled);

        public static List<IMessage> Read(ref Utf8JsonReader reader, JsonSerializerOptions options)
        {
            List<IMessage> messages = [];
            try
            {
                if (reader.TokenType == JsonTokenType.StartArray)
                {
                    using JsonDocument doc = JsonDocument.ParseValue(ref reader);
                    foreach (JsonElement element in doc.RootElement.EnumerateArray())
                    {
                        messages.Add(IMessageConverter.Parse(element));
                    }
                }
                else if (reader.TokenType == JsonTokenType.String)
                {
                    messages = ParseCQCode(reader.GetString() ?? "");
                }
                else
                {
                    reader.Skip();
                }
            }
            catch
            {
                messages = [];
            }

            if (messages.Count == 0) messages.Add(new TextMessage(""));
            return messages;
        }

        public static List<IMessage> ParseCQCode(string message)
        {
            List<IMessage> messages = [];
            if (message == "")
            {
                messages.Add(new TextMessage(""));
                return messages;
            }

            int lastIndex = 0;
            foreach (Match match in CQCodeRegex.Matches(message))
            {
                if (match.Index > lastIndex)
                {
                    messages.Add(new TextMessage(Unescape(message[lastIndex..match.Index])));
                }

                string type = match.Groups[1].Value.Trim();
                Dictionary<string, string> fields = [];
                string paramText = match.Groups[2].Value;
                if (paramText.StartsWith(',')) paramText = paramText[1..];
                if (paramText != "")
                {
                    foreach (string pair in paramText.Split(','))
                    {
                        int equalIndex = pair.IndexOf('=');
                        if (equalIndex < 0)
                        {
                            string keyOnly = Unescape(pair).Trim();
                            if (keyOnly != "") fields[keyOnly] = "";
                        }
                        else
                        {
                            string key = Unescape(pair[..equalIndex]).Trim();
                            string value = Unescape(pair[(equalIndex + 1)..]);
                            fields[key] = value;
                        }
                    }
                }

                if (type != "") messages.Add(IMessageConverter.Create(type, fields));
                lastIndex = match.Index + match.Length;
            }

            if (lastIndex < message.Length)
            {
                messages.Add(new TextMessage(Unescape(message[lastIndex..])));
            }

            if (messages.Count == 0) messages.Add(new TextMessage(Unescape(message)));
            return messages;
        }

        public static string Unescape(string text)
        {
            if (text == "") return "";
            StringBuilder sb = new(text.Length);
            sb.Append(text);
            sb.Replace("&#91;", "[");
            sb.Replace("&#93;", "]");
            sb.Replace("&#44;", ",");
            sb.Replace("&amp;", "&");
            return sb.ToString();
        }
    }
}
