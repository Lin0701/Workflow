using GrapeCity.ActiveReports;

namespace WebConsole.Reports
{
    public class CompositionSectionReportSource : SectionReportSourceBase
    {
        private List<SectionReport> _subReports = null!;

        public void SetSubReportSources(IEnumerable<IReportSource> sources)
        {
            this._subReports = new List<SectionReport>(sources.Select(x => (SectionReport)x.Generate()));
        }

        protected override string GetReportName()
        {
            return "CompositionSectionReport";
        }

        protected override SectionReport CreateReport()
        {
            var report = new SectionReport();
            report.Sections.Add(GrapeCity.ActiveReports.Document.Section.SectionType.Detail, "detail");

            var subReportKeys = this._subReports
                .SelectMany(x =>
                {
                    var keys = new List<string>();
                    for (var i = 0; i < x.Parameters.Count; i++)
                    {
                        keys.Add(x.Parameters[i].Key);
                    }
                    return keys;
                })
                .Distinct();

            var allParameters = subReportKeys.Select(x => new GrapeCity.ActiveReports.SectionReportModel.Parameter { Key = x, Type = GrapeCity.ActiveReports.SectionReportModel.Parameter.DataType.String });

            report.Parameters.AddRange(allParameters.ToArray());
            report.ReportEnd += Report_ReportEnd;

            return report;
        }

        private void Report_ReportEnd(object? sender, EventArgs e)
        {
            var rpt = (SectionReport)sender!;
            rpt.Document.Pages.RemoveAt(0);

            foreach (var subRpt in this._subReports)
            {                
                for (var i = 0; i < rpt.Parameters.Count; i++)
                {
                    var param = rpt.Parameters[i];
                    subRpt.Parameters[param.Key].Value = param.Value;
                }

                subRpt.Run();
                rpt.Document.Pages.AddRange(subRpt.Document.Pages);
            }
        }
    }
}
