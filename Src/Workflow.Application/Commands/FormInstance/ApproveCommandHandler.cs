using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Threading;
using Workflow.Application.Extensions;
using Workflow.Application.Helpers;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class ApproveCommandHandler : IRequestHandler<ApproveFormCommand, bool>
    {
        private readonly WorkflowContext _context;

        public ApproveCommandHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ApproveFormCommand command, CancellationToken cancellationToken)
        {
            var user = await _context.Set<User>().FindAsync(int.Parse(command.ApproverId))
                   ?? throw new ArgumentException("查無此使用者");

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.FieldInstances)
                .Include(x => x.WorkflowStageInstances)
                .ThenInclude(x => x.WorkflowSubStageInstances)
                .FirstOrDefaultAsync(x => x.Id == long.Parse(command.FormInstanceId), cancellationToken)
                ?? throw new ArgumentException("查無此表單實例");

            var currentSubStage = formInstance.WorkflowStageInstances
                .Where(x => x.StageOrder == formInstance.StageOrder)
                .SelectMany(x => x.WorkflowSubStageInstances)
                .SingleOrDefault(x => x.Id == long.Parse(command.subStageId))
                ?? throw new ArgumentException("查無此子關卡或關卡不匹配");

            if (currentSubStage.ReviewStatus != (int)ReviewStatusType.Pending)
                throw new InvalidOperationException("此關卡已處理，無法重複簽核");

            // 3. 執行核准動作
            await ExecuteApprove(formInstance, currentSubStage, user, command.Comment, cancellationToken);

            // 4. 推進流程：若當前 StageOrder 下所有子關卡皆已完成，則尋找下一關
            bool isCurrentStageFinished = !formInstance.WorkflowStageInstances
                .Where(x => x.StageOrder == formInstance.StageOrder)
                .SelectMany(x => x.WorkflowSubStageInstances)
                .Any(x => x.ReviewStatus == (int)ReviewStatusType.Pending);

            if (isCurrentStageFinished)
            {
                ProcessTransition(formInstance, currentSubStage.WorkflowStageInstance, user);
            }

            await _context.SaveEntitiesAsync(cancellationToken);
            return true;
        }

        private async Task ExecuteApprove( FormInstance form, WorkflowSubStageInstance subStage, User user, string comment, CancellationToken cancellationToken)
        {
            var stageName = $"{subStage.WorkflowStageInstance.StageName}-{subStage.SubStageName}";
            var actionName = DescriptionExtension.GetDescriptionText<ReviewStatusType>(ReviewStatusType.Approve);
            subStage.Approve(form, stageName, actionName, comment, user);
            await _context.SaveEntitiesAsync(cancellationToken);
        }

        private void ProcessTransition(FormInstance form, WorkflowStageInstance currentStage, User user)
        {
            // 決定候選關卡：若是「前往指定關卡」則直接取該關，否則取之後的所有關卡
            var candidateStages = currentStage.TargetStageType == "前往指定關卡"
                ? form.WorkflowStageInstances.Where(x => x.StageOrder == currentStage.TargetStageOrder)
                : form.WorkflowStageInstances.Where(x => x.StageOrder > currentStage.StageOrder).OrderBy(x => x.StageOrder);

            foreach (var stage in candidateStages)
            {
                if (TryActivateStage(form, stage))
                {
                    form.SetStageOrder(stage.StageOrder, user);
                    return;
                }
            }

            // 若跑完所有候選關卡都沒有可啟用的，則結案
            form.Finished("後續關卡條件皆不符合或無下一關，系統自動結案");
        }

        private bool TryActivateStage(FormInstance form, WorkflowStageInstance stage)
        {
            var fields = form.FieldInstances.ToList();
            bool hasActiveSubStage = false;

            foreach (var sub in stage.WorkflowSubStageInstances)
            {
                if (sub.ReviewStatus != (int)ReviewStatusType.Pending) continue;

                // 規則評估
                if (!string.IsNullOrWhiteSpace(sub.ApprovalRulesJson))
                {
                    var rules = JsonConvert.DeserializeObject<List<ApprovalRuleDTO>>(sub.ApprovalRulesJson);
                    if (rules != null && !RuleEvalHelper.EvaluateAll(rules, fields))
                    {
                        sub.SetReviewStatus(ReviewStatusType.Skip);
                        continue;
                    }
                }

                hasActiveSubStage = true; // 只要有一個 Pending 且沒被 Skip，此 Stage 就算有效
            }

            return hasActiveSubStage;
        }

        //private void ToNextStage(FormInstance formInstance, WorkflowSubStageInstance currentSubStage, User user)
        //{
        //    var mainStage = formInstance.WorkflowStageInstances.First(x => x == currentSubStage.WorkflowStageInstance && x.ApprovalType == "順簽");

        //    if (mainStage.TargetStageType == "前往指定關卡")
        //    {
        //        // 直接找指定 StageOrder 的關卡（用已載入的 WorkflowStageInstances）
        //        var nextStage = formInstance.WorkflowStageInstances
        //            .FirstOrDefault(x => x.StageOrder == mainStage.TargetStageOrder);

        //        if (nextStage is null)
        //        {
        //            formInstance.Finished("找不到指定目標關卡，系統判定不需再簽，流程結案");
        //            return;
        //        }

        //        // 依規則決定下一關哪些 subStage 要跑
        //        var hasPending = ActivateStageByRules(formInstance, nextStage);

        //        if (hasPending)
        //        {
        //            formInstance.SetStageOrder(nextStage.StageOrder, user);
        //        }
        //        else
        //        {
        //            // 指定關卡存在，但所有 subStage 規則都不符合
        //            formInstance.Finished("指定目標關卡所有條件不符合，系統判定結案");
        //        }
        //    }
        //    else
        //    {
        //        // 一般情況：找「StageOrder > mainStage.StageOrder」的後續關卡
        //        var nextStages = formInstance.WorkflowStageInstances
        //            .OrderBy(x => x.StageOrder)
        //            .Where(x => x.StageOrder > mainStage.StageOrder)
        //            .ToList();

        //        if (!nextStages.Any())
        //        {
        //            formInstance.Finished("已無下一關卡，系統判定結案");
        //            return;
        //        }

        //        WorkflowStageInstance? chosenNext = null;

        //        foreach (var stage in nextStages)
        //        {
        //            var hasPending = ActivateStageByRules(formInstance, stage);

        //            if (hasPending)
        //            {
        //                chosenNext = stage;
        //                break;
        //            }
        //        }

        //        if (chosenNext is null)
        //        {
        //            // 後續所有關卡都沒有任何 Pending subStage（全部 Skipped）
        //            formInstance.Finished("後續關卡所有條件皆不符合，系統判定結案");
        //        }
        //        else
        //        {
        //            formInstance.SetStageOrder(chosenNext.StageOrder, user);
        //        }
        //    }
        //}

        //private bool ActivateStageByRules(FormInstance formInstance, WorkflowStageInstance stage)
        //{
        //    var fieldInstances = formInstance.FieldInstances.ToList();

        //    foreach (var sub in stage.WorkflowSubStageInstances)
        //    {
        //        if (sub.ReviewStatus != (int)ReviewStatusType.Pending)
        //        {
        //            // 已經是 Approved / Skipped 的就不要動
        //            continue;
        //        }

        //        if (!string.IsNullOrWhiteSpace(sub.ApprovalRulesJson))
        //        {
        //            var approvalRules = JsonConvert.DeserializeObject<List<ApprovalRuleDTO>>(sub.ApprovalRulesJson);

        //            if (approvalRules is not null && approvalRules.Any())
        //            {
        //                var isMatch = RuleEvalHelper.EvaluateAll(approvalRules, fieldInstances);

        //                if (!isMatch)
        //                {
        //                    sub.SetReviewStatus(ReviewStatusType.Skip);
        //                }
        //            }
        //        }
        //        // 沒規則 = 保持 Pending → 當作要跑
        //    }

        //    return stage.WorkflowSubStageInstances.Any(x => x.ReviewStatus == (int)ReviewStatusType.Pending);
        //}
    }
}
