using System.Text.Json;
using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    /// <summary>
    /// 未专门建模的消息段（json/xml/mface/music 等）的原始数据容器，保证收发时不会丢失字段。
    /// </summary>
    public class RawData : IData
    {
        public string label { get; set; } = "";
        public JsonElement raw { get; set; }
        public Dictionary<string, string> fields { get; set; } = [];

        public override string ToString() => label;
    }
}
