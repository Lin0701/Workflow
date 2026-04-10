using MediatR;
using Microsoft.EntityFrameworkCore;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class CancelCommandHandler : IRequestHandler<CancelFormCommand, bool>
    {
        private readonly WorkflowContext _context;

        public CancelCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(CancelFormCommand command, CancellationToken cancellationToken)
        {
            var user = await _context.Set<User>().FindAsync(int.Parse(command.ApproverId))
                ?? throw new ArgumentNullException("查無此使用者");

            var formInstanceId = long.Parse(command.FormInstanceId);

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.FieldInstances)
                .Include(x => x.WorkflowStageInstances)
                .FirstOrDefaultAsync(x => x.Id == formInstanceId, cancellationToken)
                ?? throw new ArgumentNullException("查無此表單實例");

            formInstance.Canceled("草稿", command.Comment, user);

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
