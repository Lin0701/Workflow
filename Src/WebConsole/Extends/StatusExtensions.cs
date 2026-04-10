using WebConsole.Infrastructure.Codes;

namespace WebConsole.Extends
{
    public static class StatusExtensions
    {
        public static string GetChipColor(this int status) => status switch
        {
            StatusType.Delete => "error",
            StatusType.Enable => "success",
            StatusType.Disable => "warning",
            _ => "neutral"
        };
    }
}
