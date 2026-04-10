namespace WebConsole.Reports
{
    public interface IReportSourceResolver
    {
        IReportSource Resolve(string reportName);
    }
}
