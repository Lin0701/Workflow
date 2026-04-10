using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Workflow.Application.Helpers;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class ApplyCommandHandler : IRequestHandler<ApplyFormCommand, bool>
    {
        private readonly WorkflowContext _context;

        public ApplyCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ApplyFormCommand command, CancellationToken cancellationToken)
        {
            var userId = int.Parse(command.ApproverId);
            var formInstanceId = long.Parse(command.FormInstanceId);

            var user = await _context.Set<User>().FindAsync(userId)
                ?? throw new ArgumentNullException("查無此使用者");

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.FieldInstances)
                .Include(x => x.WorkflowStageInstances)
                .FirstOrDefaultAsync(x => x.Id == formInstanceId, cancellationToken)
                ?? throw new ArgumentNullException("查無此表單實例");

            formInstance.Apply("草稿", command.Comment, user);

            foreach (var item in formInstance.WorkflowStageInstances.OrderBy(x => x.StageOrder))
            {
                // 依規則決定下一關哪些 subStage 要跑
                var hasPending = ActivateStageByRules(formInstance, item);

                if (hasPending)
                {
                    formInstance.SetStageOrder(item.StageOrder, user);
                    await _context.SaveEntitiesAsync(cancellationToken);
                    return true;
                }
            }

            formInstance.Finished("找不到符合關卡，系統判定結案");
            await _context.SaveEntitiesAsync(cancellationToken);
            return true;
        }

        private bool ActivateStageByRules(FormInstance formInstance, WorkflowStageInstance stage)
        {
            var fieldInstances = formInstance.FieldInstances.ToList();

            foreach (var sub in stage.WorkflowSubStageInstances)
            {
                if (sub.ReviewStatus != (int)ReviewStatusType.Pending)
                {
                    // 已經是 Approved / Skipped 的就不要動
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(sub.ApprovalRulesJson))
                {
                    var approvalRules = JsonConvert.DeserializeObject<List<ApprovalRuleDTO>>(sub.ApprovalRulesJson);

                    if (approvalRules is not null && approvalRules.Any())
                    {
                        var isMatch = RuleEvalHelper.EvaluateAll(approvalRules, fieldInstances);

                        if (!isMatch)
                        {
                            sub.SetReviewStatus(ReviewStatusType.Skip);
                        }
                    }
                }
                // 沒規則 = 保持 Pending → 當作要跑
            }

            return stage.WorkflowSubStageInstances.Any(x => x.ReviewStatus == (int)ReviewStatusType.Pending);
        }
    }
}
