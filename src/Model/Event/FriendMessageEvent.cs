using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Framework.Interface;
using Milimoe.OneBot.Model.Content;
using Milimoe.OneBot.Model.Message;
using Milimoe.OneBot.Model.Other;

namespace Milimoe.OneBot.Model.Event
{
    /// <summary>
    /// 消息事件（私聊/好友或群临时会话）。字段对齐 LuckylilliaBot OneBot 11 MessageEvent：
    /// https://api.luckylillia.com/schema-189483988
    /// </summary>
    public class FriendMessageEvent : BaseEvent
    {
        public long time { get; set; } = 0;
        public long self_id { get; set; } = 0;
        public string message_type { get; set; } = "";
        public string sub_type { get; set; } = "";
        public long message_id { get; set; } = 0;
        public long message_seq { get; set; } = 0;
        public long real_id { get; set; } = 0;
        public long user_id { get; set; } = 0;
        /// <summary>
        /// 私聊事件中为 0；群临时会话时可能带有来源群号。
        /// </summary>
        public long group_id { get; set; } = 0;
        public List<IMessage> message { get; set; }
        /// <summary>
        /// message 的实际格式："array"（消息段数组）或 "string"（CQ 码字符串）。
        /// </summary>
        public string message_format { get; set; } = "array";
        public string raw_message { get; set; } = "";
        public int font { get; set; } = 0;
        public Sender sender { get; set; }
        public long target_id { get; set; } = 0;
        public long temp_source { get; set; } = 0;

        [JsonIgnore]
        public string detail => string.Join(" ", message.Select(m => m.data.ToString()?.Trim() ?? "")).Trim();

        public FriendMessageEvent(string post_type = "message") : base(post_type)
        {
            sender = new();
            message = [new TextMessage("")];
        }

        [JsonConstructor]
        public FriendMessageEvent(long time, long self_id, string post_type, string message_type, string sub_type, long message_id, long user_id, List<IMessage> message, string raw_message, int font, Sender sender) : base(post_type)
        {
            this.time = time;
            this.self_id = self_id;
            this.post_type = post_type;
            this.message_type = message_type;
            this.sub_type = sub_type;
            this.message_id = message_id;
            this.message_seq = message_id;
            this.user_id = user_id;
            this.message = message;
            this.raw_message = raw_message;
            this.font = font;
            this.sender = sender;
        }

        public async Task<HttpResponseMessage> SendMessage(string text, int delay = 0)
        {
            FriendMessageContent content = new(user_id);
            content.message.Add(new TextMessage(text));
            if (delay > 0)
            {
                await Task.Delay(delay);
            }
            return await HTTPPost.Post(SupportedAPI.send_private_msg, content);
        }

        public async Task<HttpResponseMessage> SendMessage(FriendMessageContent content, int delay = 0)
        {
            if (delay > 0)
            {
                await Task.Delay(delay);
            }
            return await HTTPPost.Post(SupportedAPI.send_private_msg, content);
        }
    }
}
