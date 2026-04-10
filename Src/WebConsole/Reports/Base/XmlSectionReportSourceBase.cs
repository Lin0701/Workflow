using GrapeCity.ActiveReports;
using System.Xml;

namespace WebConsole.Reports
{
    public abstract class XmlSectionReportSourceBase : SectionReportSourceBase
    {
        protected override SectionReport CreateReport()
        {
            var reportName = GetReportName();

            using (var stream = GetType().Assembly.GetManifestResourceStream($"{EmbeddedReportsPrefix}.{reportName}.rpx"))
            {
                if (stream == null)
                {
                    throw new ArgumentException($"{reportName}.rpx not found");
                }

                var report = new SectionReport();
                using (var reader = XmlReader.Create(stream))
                {
                    report.LoadLayout(reader);
                    return report;
                }
            }
        }
    }
}
