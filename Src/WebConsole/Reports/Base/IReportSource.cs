namespace WebConsole.Reports
{
    public interface IReportSource
    {
        string ReportName { get; }
        object Generate();
    }
}
