using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Framework.Interface;
using Milimoe.OneBot.Model.Message;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Model.Event
{
    /// <summary>
    /// 消息事件（群聊）。字段对齐 LuckylilliaBot OneBot 11 MessageEvent：
    /// https://api.luckylillia.com/schema-189483988
    /// </summary>
    public class GroupMessageEvent : BaseGroupEvent
    {
        public long time { get; set; } = 0;
        public long self_id { get; set; } = 0;
        public string message_type { get; set; } = "";
        public string sub_type { get; set; } = "";
        public long message_id { get; set; } = 0;
        public long message_seq { get; set; } = 0;
        public long real_id { get; set; } = 0;
        public long user_id { get; set; } = 0;
        public Anonymous anonymous { get; set; }
        public List<IMessage> message { get; set; }
        /// <summary>
        /// message 的实际格式："array"（消息段数组）或 "string"（CQ 码字符串）。
        /// </summary>
        public string message_format { get; set; } = "array";
        public string raw_message { get; set; } = "";
        public int font { get; set; } = 0;
        public Sender sender { get; set; }
        /// <summary>
        /// 自身消息（post_type=message_sent）时的目标 ID。
        /// </summary>
        public long target_id { get; set; } = 0;
        /// <summary>
        /// 临时会话来源。
        /// </summary>
        public long temp_source { get; set; } = 0;

        [JsonIgnore]
        public string detail => string.Join(" ", message.Select(m => m.data.ToString()?.Trim() ?? "")).Trim();

        public GroupMessageEvent(long group_id = 0, string post_type = "message") : base(group_id, post_type)
        {
            anonymous = new();
            sender = new();
            message = [new TextMessage("")];
        }

        [JsonConstructor]
        public GroupMessageEvent(long time, long self_id, string post_type, string message_type, string sub_type, long message_id, long group_id, long user_id, long real_id, Anonymous anonymous, List<IMessage> message, string raw_message, int font, Sender sender) : base(group_id, post_type)
        {
            this.time = time;
            this.self_id = self_id;
            this.post_type = post_type;
            this.message_type = message_type;
            this.sub_type = sub_type;
            this.message_id = message_id;
            this.message_seq = message_id;
            this.group_id = group_id;
            this.user_id = user_id;
            this.real_id = real_id;
            this.anonymous = anonymous;
            this.message = message;
            this.raw_message = raw_message;
            this.font = font;
            this.sender = sender;
        }
    }
}
