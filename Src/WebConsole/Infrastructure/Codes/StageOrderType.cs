using System.ComponentModel;

namespace WebConsole.Infrastructure.Codes
{
    public class StageOrderType
    {
        [Description("建立表單")]
        public const int Create = 1;
        [Description("結案")]
        public const int Finish = 1000;
        [Description("取消")]
        public const int Cancel = 1100;
        [Description("駁回")]
        public const int Reject = 1200;
    }
}
