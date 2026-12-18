using System.Text.Json.Serialization;

namespace Milimoe.OneBot.Model.Other
{
    /// <summary>
    /// 消息发送者。字段对齐 LuckylilliaBot MessageSender：
    /// https://api.luckylillia.com/schema-189483989
    /// </summary>
    public class Sender
    {
        public long user_id { get; set; } = 0;
        public string nickname { get; set; } = "";
        public string card { get; set; } = "";
        public string sex { get; set; } = "";
        public int age { get; set; } = 0;
        public string area { get; set; } = "";
        public string level { get; set; } = "";
        public string role { get; set; } = "";
        public string title { get; set; } = "";
        /// <summary>
        /// 来自群的临时会话时附带的群号；普通私聊/群聊中为 0 或群号。
        /// </summary>
        public long group_id { get; set; } = 0;

        public Sender()
        {

        }

        [JsonConstructor]
        public Sender(long user_id, string nickname, string card, string sex, int age, string area, string level, string role, string title, long group_id = 0)
        {
            this.user_id = user_id;
            this.nickname = nickname;
            this.card = card;
            this.sex = sex;
            this.age = age;
            this.area = area;
            this.level = level;
            this.role = role;
            this.title = title;
            this.group_id = group_id;
        }
    }
}
