using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.Core.Rendering.ReportParameters;

namespace WebConsole.Reports
{
    public abstract class ReportSourceBase : IReportSource
    {
        public const string EmbeddedReportsPrefix = "WebConsole.Reports.Layouts";

        public string ReportName => GetReportName();

        public abstract object Generate();

        protected abstract string GetReportName();
    }
}
