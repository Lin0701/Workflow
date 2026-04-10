using MediatR;
using Microsoft.EntityFrameworkCore;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class ResetReviewHistoryCommandHandler : IRequestHandler<ResetReviewHistoryCommand, bool>
    {
        private readonly WorkflowContext _context;

        public ResetReviewHistoryCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ResetReviewHistoryCommand command, CancellationToken cancellationToken)
        {
            var userId = int.Parse(command.UserId);
            var formInstanceId = long.Parse(command.FormInstanceId);

            var user = await _context.Set<User>().FindAsync(userId)
                ?? throw new ArgumentNullException("查無此使用者");

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.WorkflowStageHistorys)
                .FirstOrDefaultAsync(x => x.Id == formInstanceId, cancellationToken)
                ?? throw new ArgumentNullException("查無此表單實例");

            formInstance.ResetHistory(user);

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
