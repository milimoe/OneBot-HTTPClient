using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class ForwardData(string id) : IData
    {
        public string id { get; set; } = id;

        public override string ToString() => "[合并转发]";
    }
}
