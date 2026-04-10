using GraphQL.EntityFramework.Client;

namespace WebConsole.Infrastructure.Services.Workflow
{
    public partial interface IWorkflowQueryExecutor : IQueryExecutor
    {
    }
    
    public partial class WorkflowQueryExecutor : QueryExecutor, IWorkflowQueryExecutor
    {
        public WorkflowQueryExecutor(HttpClient client)
            : base(client, "api/graphql")
        {
        }
    }
}
