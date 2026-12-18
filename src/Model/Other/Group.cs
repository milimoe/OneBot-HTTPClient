using Milimoe.OneBot.Framework;
using Milimoe.OneBot.Model.Content;
using Milimoe.OneBot.Model.Message;

namespace Milimoe.OneBot.Model.Other
{
    /// <summary>
    /// 群信息（get_group_list / get_group_info 返回的 data 元素，含 LuckylilliaBot 扩展字段）。
    /// </summary>
    public class Group
    {
        public long group_id { get; set; } = 0;
        public string group_name { get; set; } = "";
        public string group_memo { get; set; } = "";
        public long group_create_time { get; set; } = 0;
        public int member_count { get; set; } = 0;
        public int max_member_count { get; set; } = 0;
        public string remark_name { get; set; } = "";
        public string avatar_url { get; set; } = "";
        public long owner_id { get; set; } = 0;
        public bool is_top { get; set; } = false;
        public long shut_up_all_timestamp { get; set; } = 0;
        public long shut_up_me_timestamp { get; set; } = 0;
        public bool is_freeze { get; set; } = false;
        public int active_member_count { get; set; } = 0;

        public async Task<HttpResponseMessage> SendMessage(string text, int delay = 0)
        {
            GroupMessageContent content = new(group_id);
            content.message.Add(new TextMessage(text));
            if (delay > 0)
            {
                await Task.Delay(delay);
            }
            return await HTTPPost.Post(SupportedAPI.send_group_msg, content);
        }

        public async Task<HttpResponseMessage> SendMessage(GroupMessageContent content, int delay = 0)
        {
            if (delay > 0)
            {
                await Task.Delay(delay);
            }
            return await HTTPPost.Post(SupportedAPI.send_group_msg, content);
        }
    }
}
