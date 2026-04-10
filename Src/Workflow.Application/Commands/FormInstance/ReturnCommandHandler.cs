using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Workflow.Application.Extensions;
using Workflow.Application.Helpers;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class ReturnCommandHandler : IRequestHandler<ReturnFormCommand, bool>
    {
        private readonly WorkflowContext _context;

        public ReturnCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ReturnFormCommand command, CancellationToken cancellationToken)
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

            var currentSubStage = currentStage.WorkflowSubStageInstances
                .FirstOrDefault(x => x.Id == subStageId)
                ?? throw new ArgumentNullException("查無此子關卡");

            var currentStageName = currentStage.StageName + "-" + currentSubStage.SubStageName;
            var actionName = DescriptionExtension.GetDescriptionText<ReviewStatusType>(ReviewStatusType.Return);
            currentSubStage.Return(formInstance, currentStageName, actionName, command.Comment, command.ReturnType, user);

            if (command.ReturnType == 1)
            {
                if (currentStage.WorkflowSubStageInstances.Any(x => x.ReviewStatus == (int)ReviewStatusType.Approve))
                {
                    var previousSubStage = currentStage.WorkflowSubStageInstances
                        .OrderByDescending(x => x.ReviewLevel)
                        .First(x => x.ReviewStatus == (int)ReviewStatusType.Approve);

                    previousSubStage.SetReviewStatus(ReviewStatusType.Pending);
                }
                else
                {
                    var previousStages = formInstance.WorkflowStageInstances
                        .Where(x => x.StageOrder < formInstance.StageOrder)
                        .OrderByDescending(x => x.StageOrder)
                        .ToList();

                    if (previousStages.Any())
                    {
                        bool hasPreviousStage = false;

                        foreach (var item in previousStages)
                        {
                            if (item.WorkflowSubStageInstances.Any(x => x.ReviewStatus == (int)ReviewStatusType.Approve))
                            {
                                formInstance.SetStageOrder(item.StageOrder, user);

                                foreach (var sub in item.WorkflowSubStageInstances.Where(x => x.ReviewStatus == (int)ReviewStatusType.Approve))
                                {
                                    sub.SetReviewStatus(ReviewStatusType.Pending);
                                }
                                
                                hasPreviousStage = true;
                                break;
                            }
                            else continue;
                        }

                        if (!hasPreviousStage)
                        {
                            BackToApplicant(formInstance, user);
                        }
                    }
                    else
                    {
                        BackToApplicant(formInstance, user);
                    }
                }
            }
            else
            {
                BackToApplicant(formInstance, user);
            }

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }

        private void BackToApplicant(FormInstance formInstance, User user)
        {
            formInstance.SetStageOrder((int)StageOrderType.送出申請, user);

            foreach (var stage in formInstance.WorkflowStageInstances)
            {
                foreach (var sub in stage.WorkflowSubStageInstances)
                {
                    sub.SetReviewStatus(ReviewStatusType.Pending);
                }
            }
        }
    }
}
