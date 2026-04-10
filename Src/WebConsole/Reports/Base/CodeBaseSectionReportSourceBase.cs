using GrapeCity.ActiveReports;

namespace WebConsole.Reports
{
    public abstract class CodeBaseSectionReportSourceBase<TSectionReport> : SectionReportSourceBase
        where TSectionReport : SectionReport, new()
    {
        protected override SectionReport CreateReport()
        {
            return new TSectionReport();
        }
    }
}
