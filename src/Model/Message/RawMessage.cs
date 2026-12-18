using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    /// <summary>
    /// 未专门建模的消息段（json/xml/mface/music/dice/rps/contact/shake/keyboard/flash_file/node 等）。
    /// 保留原始 type 与 data，读写时不丢失字段。
    /// </summary>
    public class RawMessage : BaseMessage
    {
        public override string type { get; }
        public new RawData data { get; set; }

        public RawMessage(string type, RawData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
