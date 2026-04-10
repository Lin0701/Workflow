using MediatR;
using Newtonsoft.Json;
using System.Data.Entity;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class UpdateFieldTemplateHandler : IRequestHandler<UpdateFieldTemplateCommand, bool>
    {
        private readonly WorkflowContext _context;

        public UpdateFieldTemplateHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateFieldTemplateCommand command, CancellationToken cancellationToken)
        {
            var mdUser = await _context.Set<User>().FindAsync(int.Parse(command.UserId))
                ?? throw new ArgumentNullException("查無此使用者！");

            var formTemplate = await _context.Set<FormTemplate>().FindAsync(long.Parse(command.FormTemplateId))
                ?? throw new ArgumentNullException("查無此表單模板");

            // 1. 存新的欄位定義 JSON
            var fieldJson = JsonConvert.SerializeObject(command.FieldGroups);
            formTemplate.AddFiedJson(mdUser, fieldJson);

            if (!string.IsNullOrEmpty(formTemplate.WorkflowJson))
            {
                // 2. 讀取原本的流程設定（關卡、子關卡、FieldPermissions 都在這裡）
                var workflowBranch = JsonConvert.DeserializeObject<List<WorkflowBranchDTO>>(formTemplate.WorkflowJson) ?? new List<WorkflowBranchDTO>();

                // 3. 建立一個 Name -> FieldTemplateDTO 的 map，方便查詢
                var templateMap = command.FieldGroups
                    .SelectMany(g => g.FieldTemplates)
                    .Where(f => !string.IsNullOrWhiteSpace(f.Name))
                    .GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                // 4. 把所有欄位名稱收集起來（當作權限欄位的標準名單）
                var allFieldNames = templateMap.Keys.ToList();

                // 5. 針對整個 workflow（所有 Branch / Stage / SubStage）同步 FieldPermissions
                foreach (var branch in workflowBranch)
                {
                    foreach (var stage in branch.WorkflowStages)
                    {
                        foreach (var subStage in stage.WorkflowSubStages)
                        {
                            SyncFieldPermissions(subStage, allFieldNames, templateMap);
                        }
                    }
                }

                // 7. 把更新後的 workflowJson 也寫回去（方法名稱依你實際 Domain 設計調整）
                var newWorkflowJson = JsonConvert.SerializeObject(workflowBranch);
                formTemplate.AddWorkflowJson(mdUser, newWorkflowJson);
            }

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }

        private void SyncFieldPermissions(WorkflowSubStageDTO subStage, List<string> allFieldNames, Dictionary<string, FieldTemplateDTO> templateMap)
        {
            // 先刪掉 FieldPermissions 中「Name 不在 FieldTemplate 名單」的
            subStage.FieldPermissions.RemoveAll(fp => !allFieldNames.Contains(fp.FieldName, StringComparer.OrdinalIgnoreCase));

            // 目前已有的欄位名稱
            var existingNames = subStage.FieldPermissions
                .Select(fp => fp.FieldName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // 要補進去的欄位（FieldTemplate 有，但 FieldPermissions 沒有）
            var missingNames = allFieldNames
                .Where(name => !existingNames.Contains(name));

            foreach (var name in missingNames)
            {
                var template = templateMap[name]; // 如果之後要依欄位型態給不同預設，可以用這個

                subStage.FieldPermissions.Add(new FieldPermissionDTO
                {
                    FieldName = name,
                    IsRequired = false,
                    IsReadOnly = true
                });
            }
        }
    }
}
