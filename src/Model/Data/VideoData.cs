using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class VideoData : IData
    {
        public string file { get; set; } = "";
        public string url { get; set; } = "";
        public string path { get; set; } = "";
        public string file_size { get; set; } = "";
        public string thumb { get; set; } = "";
        public string name { get; set; } = "";

        public int cache { get; set; } = 1;
        public int proxy { get; set; } = 1;
        public long timeout { get; set; } = 0;

        public VideoData(string file = "", string url = "")
        {
            this.file = file;
            this.url = url;
        }

        public override string ToString() => "[视频]";
    }
}
