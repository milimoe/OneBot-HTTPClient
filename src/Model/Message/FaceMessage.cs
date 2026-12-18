using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    public class FaceMessage : BaseMessage
    {
        public override string type { get; } = "face";
        public new FaceData data { get; set; }

        public FaceMessage(string id)
        {
            data = new FaceData(id);
            base.data = data;
        }

        [JsonConstructor]
        public FaceMessage(string type, FaceData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
