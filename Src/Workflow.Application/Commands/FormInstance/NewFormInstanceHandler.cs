using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class NewFormInstanceHandler : IRequestHandler<NewFormInstanceCommand, long>
    {
        private readonly WorkflowContext _context;
        private readonly IdGenerator _idGenerator;

        public NewFormInstanceHandler(WorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<long> Handle(NewFormInstanceCommand command, CancellationToken cancellationToken)
        {
            var user = await _context.Set<User>().FindAsync(int.Parse(command.CRUserId)) 
                ?? throw new ArgumentNullException("查無此使用者");

            var template = await _context.Set<FormTemplate>()
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == long.Parse(command.FormTemplateId))
                ?? throw new ArgumentNullException("查無此模板");

            #region 取號
            // 3. 取號資料
            var takeNo = await _context.Set<TakeNo>().FirstOrDefaultAsync(x => x.Type == "FormNo", cancellationToken);

            // 使用 "yyyyMMdd" + "001" 格式(8碼日期 + 3碼流水號 => 共11碼)
            string formNo;
            string todayStr = DateTime.Now.ToString("yyyyMMdd");

            if (takeNo is null)
            {
                formNo = todayStr + "0001";   // 例如 20250106 + 001
                takeNo = new TakeNo(formNo, "FormNo", user!);
                await _context.Set<TakeNo>().AddAsync(takeNo, cancellationToken);
            }
            else
            {
                // 假設 takeNo.No 也符合 "yyyyMMddnnn" 格式(8+3=11碼)
                var oldDate = takeNo.No.Substring(0, 8); // yyyyMMdd
                if (oldDate == todayStr && int.TryParse(takeNo.No.Substring(8, 4), out int no))
                {
                    formNo = oldDate + (no + 1).ToString("D4");
                }
                else
                {
                    formNo = todayStr + "0001";
                }

                takeNo.Set(formNo, user!);
            }
            #endregion


            var id = _idGenerator.CreateId();

            var formInstance = new FormInstance(id, template.FormTemplateName, formNo, template.Description, template.Version, user, template.Department, template);

            var flats = command.FieldGroups
                .SelectMany(g => g.FieldTemplates.Select(f => (g, f)))
                .Select(t => new
                {
                    t.g.GroupName,
                    t.g.GroupSort,
                    t.g.GroupType,
                    t.f.Label,
                    t.f.Name,
                    t.f.Value,
                    t.f.Sort,
                    t.f.Row,
                    t.f.ColumnWidth,
                    t.f.FieldWidth,
                    t.f.DefaultValue,
                    t.f.PlaceholderText,
                    t.f.FieldType,
                    FieldOptions = t.f.FieldOptions.ToList()
                }).ToList();

            foreach (var item in flats)
            {
                var fieldInstanceId = _idGenerator.CreateId();

                var fieldSettingJson = new
                {
                    item.GroupName,
                    item.GroupSort,
                    item.GroupType,
                    item.Sort,
                    item.Row,
                    item.ColumnWidth,
                    item.FieldWidth,
                    item.DefaultValue,
                    item.PlaceholderText,
                    item.FieldType,
                    item.FieldOptions,
                };

                var fieldInstance = new FieldInstance(
                    fieldInstanceId,
                    item.Label,
                    item.Name,
                    item.Value,
                    JsonConvert.SerializeObject(fieldSettingJson)
                );

                formInstance.AddFieldInstance(fieldInstance);
            }


            foreach (var item in command.WorkflowStageInstances)
            {
                var workflowInstanceId = _idGenerator.CreateId();

                var workflowInstance = new WorkflowStageInstance(
                    workflowInstanceId,
                    item.StageName,
                    item.StageType,
                    item.StageOrder,
                    item.TargetStageType,
                    item.ApprovalType,
                    item.TargetStageOrder
                );

                foreach (var sub in item.WorkflowSubStageInstances)
                {
                    var subId = _idGenerator.CreateId();
                    var approversJson = JsonConvert.SerializeObject(sub.Approvers);
                    var approvalRules = JsonConvert.SerializeObject(sub.ApprovalRules);
                    var fieldPermissionsJson = JsonConvert.SerializeObject(sub.FieldPermissions);

                    var subStageInstance = new WorkflowSubStageInstance(
                        subId,
                        sub.SubStageName,
                        sub.ReviewLevel,
                        sub.ActionNumber,
                        sub.EmailNotify,
                        sub.TeamPlusNotify,
                        approversJson,
                        approvalRules,
                        fieldPermissionsJson
                    );

                    workflowInstance.AddSubStage(subStageInstance);
                }

                formInstance.AddWorkflowStageInstance(workflowInstance);
            }

            await _context.Set<FormInstance>().AddAsync(formInstance);

            await _context.SaveEntitiesAsync(cancellationToken);

            return formInstance.Id;
        }
    }
}
