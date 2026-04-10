using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Linq;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class EditFormInstanceHandler : IRequestHandler<EditFormInstanceCommand, bool>
    {
        private readonly WorkflowContext _context;
        private readonly IdGenerator _idGenerator;

        public EditFormInstanceHandler(WorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<bool> Handle(EditFormInstanceCommand command, CancellationToken cancellationToken)
        {
            var user = await _context.Set<User>().FindAsync(int.Parse(command.MDUserId))
                ?? throw new ArgumentNullException("查無此使用者");

            var formInstance = await _context.Set<FormInstance>()
                .Include(x => x.FieldInstances)
                .Include(x => x.WorkflowStageInstances)
                .ThenInclude(x => x.WorkflowSubStageInstances)
                .FirstOrDefaultAsync(x => x.Id == long.Parse(command.FormInstanceId), cancellationToken)
                ?? throw new ArgumentNullException("查無此表單實例");

            #region 更新欄位

            // 1) 以「載入時的既有集合」為基準
            var existingById = formInstance.FieldInstances.ToDictionary(x => x.Id);

            // 2) 前端帶回的 Id（能解析成 long 的）
            var incomingIds = new HashSet<long>(command.FieldInstances
                .Where(x => long.TryParse(x.Id, out _))
                .Select(x => long.Parse(x.Id))
            );

            // 3) 先刪除：舊資料中不在前端清單裡的
            var toDeleteIds = existingById.Keys.Except(incomingIds).ToList();
            foreach (var delId in toDeleteIds)
            {
                var entity = existingById[delId];
                formInstance.RemoveFieldInstance(entity);
            }

            // 4) Upsert
            foreach (var item in command.FieldInstances)
            {
                var fieldSettingJson = JsonConvert.SerializeObject(item.FieldSetting);

                if (long.TryParse(item.Id, out var fid) && existingById.TryGetValue(fid, out var entity))
                {
                    // 更新
                    if (entity.Value != item.Value) entity.SetValue(item.Value);
                }
                else
                {
                    // 新增
                    var newId = _idGenerator.CreateId();
                    var newEntity = new FieldInstance(newId, item.Label, item.Name, item.Value, fieldSettingJson);
                    formInstance.AddFieldInstance(newEntity);
                }
            }

            #endregion

            #region 更新流程

            if (command.WorkflowStageInstances is not null)
            {
                // 先抓目前表單裡的所有 Stage（舊資料）
                var existingStages = formInstance.WorkflowStageInstances.ToList();

                foreach (var dto in command.WorkflowStageInstances)
                {
                    var stage = existingStages.FirstOrDefault(x => x.Id == long.Parse(dto.Id));

                    if (dto.Id != default && stage is not null)
                    {
                        // 更新 Stage 
                        stage.Update(
                            dto.StageName, 
                            dto.StageType, 
                            dto.StageOrder, 
                            dto.TargetStageType, 
                            dto.ApprovalType, 
                            dto.TargetStageOrder
                        );
                    }
                    else
                    {
                        // 新增 Stage
                        var newId = _idGenerator.CreateId();

                        stage = new WorkflowStageInstance(
                            newId,
                            dto.StageName,
                            dto.StageType,
                            dto.StageOrder,
                            dto.TargetStageType,
                            dto.ApprovalType,
                            dto.TargetStageOrder
                        );

                        formInstance.AddWorkflowStageInstance(stage);
                    }

                    // === 接著針對這個 Stage 處理 SubStage 差異更新 ===
                    var existingSubStages = stage.WorkflowSubStageInstances.ToList();

                    if (dto.WorkflowSubStageInstances is not null)
                    {
                        foreach (var subItem in dto.WorkflowSubStageInstances)
                        {
                            var subStage = existingSubStages.FirstOrDefault(x => x.Id == long.Parse(subItem.Id));

                            if (subStage is not null)
                            {
                                var approversJson = JsonConvert.SerializeObject(subItem.Approvers);
                                var approvalRulesJson = JsonConvert.SerializeObject(subItem.ApprovalRules);
                                var fieldPermissionsJson = JsonConvert.SerializeObject(subItem.FieldPermissions);

                                subStage.Update(
                                    subItem.SubStageName,
                                    subItem.ReviewLevel,
                                    subItem.ActionNumber,
                                    subItem.EmailNotify,
                                    subItem.TeamPlusNotify,
                                    approversJson,
                                    approvalRulesJson,
                                    fieldPermissionsJson
                                );
                            }
                            else
                            {
                                var subId = _idGenerator.CreateId();
                                var approversJson = JsonConvert.SerializeObject(subItem.Approvers);
                                var approvalRulesJson = JsonConvert.SerializeObject(subItem.ApprovalRules);
                                var fieldPermissionsJson = JsonConvert.SerializeObject(subItem.FieldPermissions);

                                subStage = new WorkflowSubStageInstance(
                                    subId,
                                    subItem.SubStageName,
                                    subItem.ReviewLevel,
                                    subItem.ActionNumber,
                                    subItem.EmailNotify,
                                    subItem.TeamPlusNotify,
                                    approversJson,
                                    approvalRulesJson,
                                    fieldPermissionsJson
                                );

                                stage.AddSubStage(subStage);
                            }
                        }
                    }

                    // 1-2 刪除「已存在但前端沒傳回來」的 SubStage
                    var commandSubIds = dto.WorkflowSubStageInstances
                        .Select(x => x.Id)
                        .Where(id => id != default)
                        .ToHashSet();

                    foreach (var oldSub in existingSubStages)
                    {
                        if (!commandSubIds.Contains(oldSub.Id.ToString()))
                        {
                            stage.RemoveSubStage(oldSub);
                        }
                    }
                }

                // 2. 刪除「已存在但前端沒傳回來」的 Stage
                var commandStageIds = command.WorkflowStageInstances
                        .Select(x => x.Id)
                        .Where(id => id != default)
                        .ToHashSet();

                foreach (var oldStage in existingStages)
                {
                    if (!commandStageIds.Contains(oldStage.Id.ToString()))
                    {
                        formInstance.RemoveWorkflowStageInstance(oldStage);
                    }
                }
            }

            #endregion

            formInstance.Modify(user);
            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
