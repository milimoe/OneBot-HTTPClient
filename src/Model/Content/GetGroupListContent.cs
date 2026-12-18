using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Content
{
    public class GetGroupListContent(bool no_cache = false) : IContent
    {
        public bool no_cache { get; set; } = no_cache;

        [JsonIgnore]
        public string detail => $"获取群列表，是否不使用缓存：{no_cache}。";
    }
}
