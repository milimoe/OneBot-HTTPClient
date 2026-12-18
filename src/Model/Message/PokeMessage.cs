using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    public class PokeMessage : BaseMessage
    {
        public override string type { get; } = "poke";
        public new PokeData data { get; set; }

        public PokeMessage(string qq = "", string id = "")
        {
            data = new PokeData(qq, id);
            base.data = data;
        }

        [JsonConstructor]
        public PokeMessage(string type, PokeData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
