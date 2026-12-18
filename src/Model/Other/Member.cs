namespace Milimoe.OneBot.Model.Other
{
    /// <summary>
    /// 群成员信息（get_group_member_list / get_group_member_info 返回的 data 元素，含 LuckylilliaBot 扩展字段）。
    /// </summary>
    public class Member
    {
        public long group_id { get; set; } = 0;
        public long user_id { get; set; } = 0;
        public string nickname { get; set; } = "";
        public string card { get; set; } = "";
        public string card_or_nickname { get; set; } = "";
        public string sex { get; set; } = "";
        public int age { get; set; } = 0;
        public string area { get; set; } = "";
        public long join_time { get; set; } = 0;
        public long last_sent_time { get; set; } = 0;
        public string level { get; set; } = "";
        public int qq_level { get; set; } = 0;
        public string role { get; set; } = "";
        public bool unfriendly { get; set; } = false;
        public string title { get; set; } = "";
        public long title_expire_time { get; set; } = 0;
        public bool card_changeable { get; set; } = true;
        public bool is_robot { get; set; } = false;
        public long shut_up_timestamp { get; set; } = 0;
    }
}
