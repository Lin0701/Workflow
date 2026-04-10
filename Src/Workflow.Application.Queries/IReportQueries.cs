namespace Workflow.Application.Queries
{
    public interface IReportQueries
    {
        ValueTask<IEnumerable<Dictionary<string, object>>> GetFieldDataAsync(string formInstanceId, int groupSort);

        ValueTask<IEnumerable<Dictionary<string, object>>> GetTableDataAsync(string formInstanceId, int groupSort);

        ValueTask<IEnumerable<Dictionary<string, object>>> GetHeadAsync(string formId);

        ValueTask<IEnumerable<Dictionary<string, object>>> GetBodyAsync(string formId);

        ValueTask<IEnumerable<Dictionary<string, object>>> GetReviewDataAsync(string formInstanceId);
    }
}
