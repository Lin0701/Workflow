using Workflow.Application.Queries.Models;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries
{
    public interface IFormInstanceQueries
    {
        ValueTask<IEnumerable<Dictionary<string, object>>> GetWorkflowStageDataAsync(string formTemplateId, string brunchName, string userId, CancellationToken cancellationToken);
        ValueTask<IEnumerable<Dictionary<string, object>>> GetReviewDataAsync(string formName, string departmentId, string userId, CancellationToken cancellationToken);
    }
}
