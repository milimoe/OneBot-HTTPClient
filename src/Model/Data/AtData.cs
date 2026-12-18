using Milimoe.OneBot.Framework.Interface;

namespace Milimoe.OneBot.Model.Data
{
    public class AtData(string qq, string name = "") : IData
    {
        /// <summary>
        /// 被 @ 的 QQ 号，或 "all" 表示全体成员。
        /// </summary>
        public string qq { get; set; } = qq;

        /// <summary>
        /// 被 @ 的成员显示名（LuckylilliaBot 上报字段）。
        /// </summary>
        public string name { get; set; } = name;

        public override string ToString() => qq == "all" ? "@全体成员" : $"@{qq}";
    }
}
