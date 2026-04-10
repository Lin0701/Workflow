using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace WebConsole.Infrastructure.Codes
{
    [Flags]
    public enum ReviewStatusType
    {
        [Description("待簽核")]
        Pending = 0,
        [Description("核准")]
        Approve = 1,
        [Description("跳過")]
        Skip = 2,
        [Description("取消")]
        Cancel = 3,
        [Description("退回")]
        Return = 4,
        [Description("駁回")]
        Reject = 5,
    }
}
