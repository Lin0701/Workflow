using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.Core.Rendering.ReportParameters;

namespace WebConsole.Reports
{
    public abstract class RDLReportSourceBase : ReportSourceBase
    {
        public override object Generate()
        {
            var reportName = GetReportName();

            using (var stream = GetType().Assembly.GetManifestResourceStream($"{EmbeddedReportsPrefix}.{reportName}.rdlx"))
            {
                if (stream == null)
                {
                    throw new ArgumentException($"{reportName}.rdlx not found");
                }

                using(var reader = new StreamReader(stream))            
                {
                    var report = new PageReport(reader);

                    report.Document.LocateDataSource += Document_LocateDataSource;

                    return report;
                }
            }
        }

        private void Document_LocateDataSource(object sender, LocateDataSourceEventArgs args)
        {
            LocateDataSourceAsync(args, CancellationToken.None).GetAwaiter().GetResult();
        }

        protected virtual Task LocateDataSourceAsync(LocateDataSourceEventArgs args, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
