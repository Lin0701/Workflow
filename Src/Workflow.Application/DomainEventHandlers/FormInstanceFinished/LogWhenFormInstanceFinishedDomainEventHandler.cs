using Workflow.Domain.Events;
using Workflow.Domain.Model;
using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Workflow.Application.DomainEventHandlers.FormStatusChanged
{
    public class LogWhenFormInstanceFinishedDomainEventHandler : INotificationHandler<FormInstanceFinishedEvent>
    {
        private IWorkflowContext _context;
        private IdGenerator _idGenerator;

        public LogWhenFormInstanceFinishedDomainEventHandler(IWorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task Handle(FormInstanceFinishedEvent evt, CancellationToken cancellationToken)
        {
            var id = _idGenerator.CreateId();

            var adminUser = await _context.Set<User>().FindAsync(1) ?? throw new ArgumentNullException("查無此使用者");

            var history = new WorkflowStageHistory(id, evt.Comment, evt.StageName, evt.ActionName, "", adminUser, evt.WorkflowSubStage);

            evt.FormInstance.AddWorkflowStageHistory(history);
        }
    }
}
