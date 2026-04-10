namespace WebConsole.Reports
{
    public class ReportSourceResolver : IReportSourceResolver
    {
        private readonly IServiceProvider _serviceProvider;

        public ReportSourceResolver(IServiceProvider serviceProvider)
        {
            this._serviceProvider = serviceProvider;
        }

        public IReportSource Resolve(string reportName)
        {
            var reportSources = reportName
                .Split(":")
                .Select(x =>
                {
                    var name = x.Trim();
                    var reportSource = this._serviceProvider.GetServices<IReportSource>().FirstOrDefault(x => x.ReportName == name);
                    if (reportSource == null)
                    {
                        throw new ArgumentException($"'{name}' cannot find the corresponding ReportSource Class");
                    }
                    return reportSource;
                }).ToList();

            if (reportSources.Count == 1)
            {
                return reportSources[0];
            }
            else
            {
                //if (reportSources.DistinctBy(x => x.GetType()).Count() > 1)
                //{
                //    throw new ArgumentException("one or more report types are different and cannot be merged");
                //}

                if(reportSources.First() is XmlSectionReportSourceBase)
                {
                    var compositionReportSource = new CompositionSectionReportSource();
                    compositionReportSource.SetSubReportSources(reportSources);
                    return compositionReportSource;
                }
                else
                {
                    throw new ArgumentException($"not supported for this report type to merge");
                }
            }
        }
    }
}
