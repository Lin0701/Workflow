using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Workflow.Infrastructure
{
    public class WorkflowContext : WorkflowContextBase
    {
        public WorkflowContext(DbContextOptions<WorkflowContext> options, IMediator mediator) : base(options, mediator)
        {
        }

        public WorkflowContext(DbContextOptions<WorkflowContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseLazyLoadingProxies();

            base.OnConfiguring(optionsBuilder);
        }
    }
}
