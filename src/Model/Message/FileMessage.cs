using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    public class FileMessage : BaseMessage
    {
        public override string type { get; } = "file";
        public new FileData data { get; set; }

        public FileMessage(string file, string url = "")
        {
            data = new FileData(file, url);
            base.data = data;
        }

        [JsonConstructor]
        public FileMessage(string type, FileData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
