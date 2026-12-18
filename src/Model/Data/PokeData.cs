using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class PokeData(string qq = "", string id = "") : IData
    {
        public string qq { get; set; } = qq;
        public string id { get; set; } = id;

        public override string ToString() => "[戳一戳]";
    }
}
