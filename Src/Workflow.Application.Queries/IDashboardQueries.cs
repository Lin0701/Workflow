using Workflow.Application.Queries.Models;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries
{
    public interface IDashboardQueries
    {
        ValueTask<Dictionary<string, object>> GetAverageTimeDataAsync(CancellationToken cancellationToken);
        ValueTask<string> GetPendingReviewDataAsync(CancellationToken cancellationToken);
        ValueTask<string> GetSavePaperDataAsync(CancellationToken cancellationToken);
        ValueTask<IEnumerable<Dictionary<string, object>>> GetStayCaseDataAsync(CancellationToken cancellationToken);
        ValueTask<IEnumerable<Dictionary<string, object>>> GetDeptCaseDataAsync(DateTime date, CancellationToken cancellationToken);
        ValueTask<IEnumerable<Dictionary<string, object>>> GetAvgDataAsync(DateTime date, CancellationToken cancellationToken);
    }
}
