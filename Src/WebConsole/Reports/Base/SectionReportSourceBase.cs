using GrapeCity.ActiveReports;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Reports
{
    public abstract class SectionReportSourceBase : ReportSourceBase
    {
        private IEnumerator<IDictionary<string, object>> _data = null!;

        public override object Generate()
        {
            var report = CreateReport();

            report.Document.Printer.PrinterName = string.Empty;

            report.DataInitialize += Report_DataInitialize;
            report.FetchData += Report_FetchData;
            report.NoData += Report_NoData;

            return report;
        }

        private void Report_NoData(object? sender, EventArgs e)
        {
            //var report = (SectionReport)sender!;
            //report.Cancel();
        }

        #region Events

        private void Report_DataInitialize(object? sender, EventArgs e)
        {
            var report = (SectionReport)sender!;

            try
            {
                var task = Task.Run<IEnumerable<IDictionary<string, object>>>(async () => await LoadDataAsync(report, CancellationToken.None));
                var data = task.Result;

                var dict = data.FirstOrDefault();

                if (dict != null)
                {
                    foreach (var key in dict.Keys)
                    {
                        report.Fields.Add(key);
                    }
                }

                this._data = data.GetEnumerator();
            }
            catch (AggregateException errs)
            {
                var errorMeesages = new List<string>();
                foreach (var err in errs.InnerExceptions)
                {
                    switch (err)
                    {
                        case WorkflowApiException<ValidationProblemDetails> d:
                            errorMeesages.AddRange(d.Result.Errors.SelectMany(x => x.Value));
                            break;
                        default:
                            errorMeesages.Add(err.Message);
                            break;
                    }
                }

                var message = string.Join("\n", errorMeesages);
                throw new Exception(message);
            }
        }

        private void Report_FetchData(object sender, SectionReport.FetchEventArgs eArgs)
        {
            var report = (SectionReport)sender;

            if (this._data.MoveNext())
            {
                for (var i = 0; i < report.Fields.Count; i++)
                {
                    var field = report.Fields[i];
                    field.Value = this._data.Current[field.Name];
                }

                eArgs.EOF = false;
            }
            else
            {
                eArgs.EOF = true;
            }
        }

        #endregion

        protected abstract SectionReport CreateReport();

        protected virtual Task<IEnumerable<IDictionary<string, object>>> LoadDataAsync(SectionReport report, CancellationToken cancellationToken)
        {
            return Task.FromResult(Enumerable.Empty<IDictionary<string, object>>());
        }
    }
}
