using Workflow.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Workflow.Application.Queries
{
    public class WorkflowQueryContext : WorkflowContextBase
    {
        public WorkflowQueryContext(DbContextOptions<WorkflowQueryContext> options, IMediator mediator) : base(options, mediator)
        {
        }

        public WorkflowQueryContext(DbContextOptions<WorkflowQueryContext> options) : base(options)
        {
        }
    }
}
