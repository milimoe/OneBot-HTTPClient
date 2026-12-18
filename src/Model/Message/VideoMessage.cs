using System.Text.Json.Serialization;
using Milimoe.OneBot.Framework.Base;
using Milimoe.OneBot.Model.Data;

namespace Milimoe.OneBot.Model.Message
{
    public class VideoMessage : BaseMessage
    {
        public override string type { get; } = "video";
        public new VideoData data { get; set; }

        public VideoMessage(string file, string url = "")
        {
            data = new VideoData(file, url);
            base.data = data;
        }

        [JsonConstructor]
        public VideoMessage(string type, VideoData data)
        {
            this.type = type;
            this.data = data;
            base.data = data;
        }
    }
}
