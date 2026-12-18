using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    public class ForwardMessage : BaseMessage
    {
        public override string type { get; } = "forward";
        public new ForwardData data { get; set; }

        public ForwardMessage(string id)
        {
            data = new ForwardData(id);
            base.data = data;
        }

        [JsonConstructor]
        public ForwardMessage(string type, ForwardData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
