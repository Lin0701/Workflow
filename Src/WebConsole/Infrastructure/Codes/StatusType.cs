using DocumentFormat.OpenXml.Drawing.Diagrams;
using System.ComponentModel;

namespace WebConsole.Infrastructure.Codes
{
    public class StatusType
    {
        [Description("啟用")]
        public const int Enable = 1;

        [Description("禁用")]
        public const int Disable = 2;

        [Description("刪除")]
        public const int Delete = 0;
    }
}
