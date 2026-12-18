using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class ImageData : IData
    {
        public string file { get; set; } = "";
        public string url { get; set; } = "";
        public string file_size { get; set; } = "";
        public string summary { get; set; } = "";
        public string subType { get; set; } = "";
        public string type { get; set; } = "";
        public string thumb { get; set; } = "";
        public string name { get; set; } = "";

        public int cache { get; set; } = 1;
        public int proxy { get; set; } = 1;
        public long timeout { get; set; } = 0;

        public ImageData(string file, string url = "")
        {
            this.file = file;
            this.url = url;
        }

        public override string ToString() => "[图片]";
    }
}
