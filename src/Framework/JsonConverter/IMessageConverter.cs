using System.Text.Json;
using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Interface;
using Milimoe.OneBot.Framework.Utility;
using Milimoe.OneBot.Model.Data;
using Milimoe.OneBot.Model.Message;

namespace Milimoe.OneBot.Framework.JsonConverter
{
    public class IMessageConverter : JsonConverter<IMessage>
    {
        public override IMessage Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument doc = JsonDocument.ParseValue(ref reader);
            return Parse(doc.RootElement);
        }

        /// <summary>
        /// 从消息段 JsonElement 解析消息对象，兼容 LuckylilliaBot 上报的所有消息段类型。
        /// </summary>
        public static IMessage Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object) return new TextMessage("");
            string type = JsonReadUtility.GetString(root, "type").Trim();
            if (type == "") type = "text";
            if (root.TryGetProperty("data", out JsonElement data) && data.ValueKind != JsonValueKind.Object)
            {
                data = default;
            }
            return Create(type, data);
        }

        public static IMessage Create(string type, JsonElement data)
        {
            return type switch
            {
                "text" => new TextMessage(type, new TextData(JsonReadUtility.GetString(data, "text"))),
                "at" => new AtMessage(type, new AtData(JsonReadUtility.GetString(data, "qq"), JsonReadUtility.GetString(data, "name"))),
                "image" => new ImageMessage(type, new ImageData(JsonReadUtility.GetString(data, "file"), JsonReadUtility.GetString(data, "url"))
                {
                    file_size = JsonReadUtility.GetString(data, "file_size"),
                    summary = JsonReadUtility.GetString(data, "summary"),
                    subType = JsonReadUtility.GetString(data, "subType"),
                    type = JsonReadUtility.GetString(data, "type"),
                    thumb = JsonReadUtility.GetString(data, "thumb"),
                    name = JsonReadUtility.GetString(data, "name"),
                    cache = JsonReadUtility.GetInt32(data, "cache", 1),
                    proxy = JsonReadUtility.GetInt32(data, "proxy", 1),
                    timeout = JsonReadUtility.GetInt64(data, "timeout")
                }),
                "record" => new RecordMessage(type, new RecordData(JsonReadUtility.GetString(data, "file"), JsonReadUtility.GetString(data, "url"))
                {
                    path = JsonReadUtility.GetString(data, "path"),
                    file_size = JsonReadUtility.GetString(data, "file_size"),
                    thumb = JsonReadUtility.GetString(data, "thumb"),
                    name = JsonReadUtility.GetString(data, "name"),
                    magic = JsonReadUtility.GetInt32(data, "magic"),
                    cache = JsonReadUtility.GetInt32(data, "cache", 1),
                    proxy = JsonReadUtility.GetInt32(data, "proxy", 1),
                    timeout = JsonReadUtility.GetInt64(data, "timeout")
                }),
                "video" => new VideoMessage(type, new VideoData(JsonReadUtility.GetString(data, "file"), JsonReadUtility.GetString(data, "url"))
                {
                    path = JsonReadUtility.GetString(data, "path"),
                    file_size = JsonReadUtility.GetString(data, "file_size"),
                    thumb = JsonReadUtility.GetString(data, "thumb"),
                    name = JsonReadUtility.GetString(data, "name"),
                    cache = JsonReadUtility.GetInt32(data, "cache", 1),
                    proxy = JsonReadUtility.GetInt32(data, "proxy", 1),
                    timeout = JsonReadUtility.GetInt64(data, "timeout")
                }),
                "file" => new FileMessage(type, new FileData(JsonReadUtility.GetString(data, "file"), JsonReadUtility.GetString(data, "url"))
                {
                    path = JsonReadUtility.GetString(data, "path"),
                    file_size = JsonReadUtility.GetString(data, "file_size"),
                    file_id = JsonReadUtility.GetString(data, "file_id"),
                    thumb = JsonReadUtility.GetString(data, "thumb"),
                    name = JsonReadUtility.GetString(data, "name")
                }),
                "reply" => new ReplyMessage(type, new ReplyData(JsonReadUtility.GetString(data, "id"))),
                "face" => new FaceMessage(type, new FaceData(JsonReadUtility.GetString(data, "id"))),
                "markdown" => new MarkdownMessage(type, new MarkdownData(ReadMarkdownContent(data))),
                "poke" => new PokeMessage(type, new PokeData(JsonReadUtility.GetString(data, "qq"), JsonReadUtility.GetString(data, "id"))),
                "forward" => new ForwardMessage(type, new ForwardData(JsonReadUtility.GetString(data, "id"))),
                _ => new RawMessage(type, new RawData
                {
                    label = GetLabel(type),
                    raw = data.ValueKind == JsonValueKind.Undefined ? default : data.Clone()
                })
            };
        }

        private static string ReadMarkdownContent(JsonElement data)
        {
            string content = JsonReadUtility.GetString(data, "content");
            return content != "" ? content : JsonReadUtility.GetString(data, "data");
        }

        /// <summary>
        /// 从 CQ 码参数（全部为字符串）创建消息段。
        /// </summary>
        public static IMessage Create(string type, IDictionary<string, string> fields)
        {
            string Get(string key) => fields.TryGetValue(key, out string? value) ? value : "";
            switch (type)
            {
                case "text":
                    return new TextMessage(Get("text"));
                case "at":
                    return new AtMessage(type, new AtData(Get("qq"), Get("name")));
                case "image":
                    return new ImageMessage(type, new ImageData(Get("file"), Get("url"))
                    {
                        file_size = Get("file_size"),
                        summary = Get("summary"),
                        subType = Get("subType"),
                        type = Get("type"),
                        thumb = Get("thumb"),
                        name = Get("name")
                    });
                case "record":
                    return new RecordMessage(type, new RecordData(Get("file"), Get("url"))
                    {
                        path = Get("path"),
                        file_size = Get("file_size"),
                        thumb = Get("thumb"),
                        name = Get("name")
                    });
                case "video":
                    return new VideoMessage(type, new VideoData(Get("file"), Get("url"))
                    {
                        path = Get("path"),
                        file_size = Get("file_size"),
                        thumb = Get("thumb"),
                        name = Get("name")
                    });
                case "file":
                    return new FileMessage(type, new FileData(Get("file"), Get("url"))
                    {
                        path = Get("path"),
                        file_size = Get("file_size"),
                        file_id = Get("file_id"),
                        thumb = Get("thumb"),
                        name = Get("name")
                    });
                case "reply":
                    return new ReplyMessage(type, new ReplyData(Get("id")));
                case "face":
                    return new FaceMessage(type, new FaceData(Get("id")));
                case "markdown":
                    string content = fields.TryGetValue("content", out string? c) ? c : Get("data");
                    return new MarkdownMessage(type, new MarkdownData(content));
                case "poke":
                    return new PokeMessage(type, new PokeData(Get("qq"), Get("id")));
                case "forward":
                    return new ForwardMessage(type, new ForwardData(Get("id")));
                default:
                    return new RawMessage(type, new RawData { label = GetLabel(type), fields = new Dictionary<string, string>(fields) });
            }
        }

        public static string GetLabel(string type)
        {
            return type switch
            {
                "face" => "[表情]",
                "mface" => "[表情]",
                "json" => "[卡片消息]",
                "xml" => "[XML消息]",
                "forward" => "[合并转发]",
                "node" => "[聊天记录]",
                "poke" => "[戳一戳]",
                "dice" => "[骰子]",
                "rps" => "[猜拳]",
                "music" => "[音乐卡片]",
                "contact" => "[名片]",
                "shake" => "[窗口抖动]",
                "keyboard" => "[按钮]",
                "flash_file" => "[闪传文件]",
                "video" => "[视频]",
                "file" => "[文件]",
                _ => $"[{type}]"
            };
        }

        public override void Write(Utf8JsonWriter writer, IMessage value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("type", value.type);
            writer.WritePropertyName("data");
            writer.WriteStartObject();

            switch (value)
            {
                case AtMessage at:
                    WriteString(writer, "qq", at.data.qq);
                    if (at.data.name != "") WriteString(writer, "name", at.data.name);
                    break;
                case ImageMessage image:
                    WriteString(writer, "file", image.data.file);
                    if (image.data.url != "") WriteString(writer, "url", image.data.url);
                    WriteOptional(writer, "file_size", image.data.file_size);
                    WriteOptional(writer, "summary", image.data.summary);
                    WriteOptional(writer, "subType", image.data.subType);
                    if (image.data.type != "") WriteString(writer, "type", image.data.type);
                    WriteOptional(writer, "thumb", image.data.thumb);
                    WriteOptional(writer, "name", image.data.name);
                    break;
                case RecordMessage record:
                    WriteString(writer, "file", record.data.file);
                    if (record.data.url != "") WriteString(writer, "url", record.data.url);
                    WriteOptional(writer, "path", record.data.path);
                    WriteOptional(writer, "file_size", record.data.file_size);
                    WriteOptional(writer, "thumb", record.data.thumb);
                    WriteOptional(writer, "name", record.data.name);
                    break;
                case VideoMessage video:
                    WriteString(writer, "file", video.data.file);
                    if (video.data.url != "") WriteString(writer, "url", video.data.url);
                    WriteOptional(writer, "path", video.data.path);
                    WriteOptional(writer, "file_size", video.data.file_size);
                    WriteOptional(writer, "thumb", video.data.thumb);
                    WriteOptional(writer, "name", video.data.name);
                    break;
                case FileMessage file:
                    WriteString(writer, "file", file.data.file);
                    if (file.data.url != "") WriteString(writer, "url", file.data.url);
                    WriteOptional(writer, "path", file.data.path);
                    WriteOptional(writer, "file_size", file.data.file_size);
                    WriteOptional(writer, "file_id", file.data.file_id);
                    WriteOptional(writer, "thumb", file.data.thumb);
                    WriteOptional(writer, "name", file.data.name);
                    break;
                case MarkdownMessage markdown:
                    WriteString(writer, "content", markdown.data.content);
                    break;
                case ReplyMessage reply:
                    WriteString(writer, "id", reply.data.id);
                    break;
                case FaceMessage face:
                    WriteString(writer, "id", face.data.id);
                    break;
                case PokeMessage poke:
                    WriteString(writer, "qq", poke.data.qq);
                    WriteString(writer, "id", poke.data.id);
                    break;
                case ForwardMessage forward:
                    WriteString(writer, "id", forward.data.id);
                    break;
                case RawMessage raw:
                    if (raw.data.raw.ValueKind == JsonValueKind.Object)
                    {
                        raw.data.raw.WriteTo(writer);
                    }
                    else
                    {
                        foreach (KeyValuePair<string, string> pair in raw.data.fields)
                        {
                            writer.WriteString(pair.Key, pair.Value);
                        }
                    }
                    break;
                case TextMessage text:
                    WriteString(writer, "text", text.data.text);
                    break;
                default:
                    WriteString(writer, "text", value.data?.ToString() ?? "");
                    break;
            }

            writer.WriteEndObject();
            writer.WriteEndObject();
        }

        private static void WriteString(Utf8JsonWriter writer, string name, string value)
        {
            writer.WriteString(name, value ?? "");
        }

        private static void WriteOptional(Utf8JsonWriter writer, string name, string value)
        {
            if (!string.IsNullOrEmpty(value)) writer.WriteString(name, value);
        }
    }
}
