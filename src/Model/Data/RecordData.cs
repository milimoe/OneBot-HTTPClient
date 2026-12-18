using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class RecordData : IData
    {
        public string file { get; set; } = "";
        public string url { get; set; } = "";
        public string path { get; set; } = "";
        public string file_size { get; set; } = "";
        public string thumb { get; set; } = "";
        public string name { get; set; } = "";

        public int magic { get; set; } = 0;
        public int cache { get; set; } = 1;
        public int proxy { get; set; } = 1;
        public long timeout { get; set; } = 0;

        public RecordData(string file, string url = "")
        {
            this.file = file;
            this.url = url;
        }

        public override string ToString() => "[录音]";
    }
}
