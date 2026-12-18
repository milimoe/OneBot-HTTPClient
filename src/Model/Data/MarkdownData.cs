using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class MarkdownData(string content) : IData
    {
        /// <summary>
        /// Markdown 内容（LuckylilliaBot / OneBot 11 MarkdownSegment 字段名为 content）。
        /// </summary>
        public string content { get; set; } = content;

        /// <summary>
        /// 旧版本字段名兼容。
        /// </summary>
        [JsonIgnore]
        public string data
        {
            get => content;
            set => content = value;
        }

        public override string ToString() => content != "" ? $"[Markdown: {(content.Length > 80 ? content[..80] : content)}]" : "";
    }
}
