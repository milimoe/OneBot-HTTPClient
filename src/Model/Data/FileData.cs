using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class FileData : IData
    {
        public string file { get; set; } = "";
        public string url { get; set; } = "";
        public string path { get; set; } = "";
        public string file_size { get; set; } = "";
        public string file_id { get; set; } = "";
        public string thumb { get; set; } = "";
        public string name { get; set; } = "";

        public FileData(string file = "", string url = "")
        {
            this.file = file;
            this.url = url;
        }

        public override string ToString() => "[文件]";
    }
}
