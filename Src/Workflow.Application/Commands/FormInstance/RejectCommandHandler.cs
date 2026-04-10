using MediatR;
using Microsoft.EntityFrameworkCore;
using Workflow.Application.Extensions;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class RejectCommandHandler : IRequestHandler<RejectFormCommand, bool>
    {
        private readonly WorkflowContext _context;

        public RejectCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(RejectFormCommand command, CancellationToken cancellationToken)
        {
            var userId = int.Parse(command.ApproverId);
            var formInstanceId = long.Parse(command.FormInstanceId);
            var subStageId = long.Parse(command.subStageId);

            var user = await _context.Set<User>().FindAsync(userId)
                ?? throw new ArgumentNullException("查無此使用者");

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.FieldInstances)
                .Include(x => x.WorkflowStageInstances)
                .FirstOrDefaultAsync(x => x.Id == formInstanceId, cancellationToken)
                ?? throw new ArgumentNullException("查無此表單實例");

            var currentStage = formInstance.WorkflowStageInstances.First(x => x.StageOrder == formInstance.StageOrder);

            var currentSubStage = currentStage.WorkflowSubStageInstances.FirstOrDefault(x => x.Id == subStageId)
                ?? throw new ArgumentNullException("查無此子關卡");

            var currentStageName = currentStage.StageName + "-" + currentSubStage.SubStageName;
            var actionName = DescriptionExtension.GetDescriptionText<ReviewStatusType>(ReviewStatusType.Reject);
            currentSubStage.Reject(formInstance, currentStageName, actionName, command.Comment, user);
            formInstance.Rejected(user);

            foreach (var item in formInstance.WorkflowStageInstances)
            {
                item.ReviewStatusInit();
            }

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
