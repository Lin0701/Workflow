using Workflow.Domain.Events;
using Workflow.Domain.Model;
using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Workflow.Application.Commands;

namespace Workflow.Application.DomainEventHandlers.FormStatusChanged
{
    public class LogWhenFormInstanceApprovedDomainEventHandler : INotificationHandler<FormInstanceApprovedEvent>
    {
        private IWorkflowContext _context;
        private IdGenerator _idGenerator;

        public LogWhenFormInstanceApprovedDomainEventHandler(IWorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task Handle(FormInstanceApprovedEvent evt, CancellationToken cancellationToken)
        {
            // 1. 取目前簽核人（一定要有，沒有就丟錯）
            var employeeCompany = await _context.Set<EmployeeCompany>()
                .Include(x => x.Employee)
                .Include(x => x.Department)
                .Include(x => x.EmployeePosition)
                .SingleOrDefaultAsync(x => x.Employee.Id == evt.User.Id && x.Active == 1, cancellationToken)
                ?? throw new InvalidOperationException("查無此簽核人員");

            // 2. 解析目前關卡的簽核人清單（可能為 null）
            var approvers = evt.WorkflowSubStage?.ApproversJson is { Length: > 0 }
                ? JsonConvert.DeserializeObject<List<ApproverInstanceDTO>>(evt.WorkflowSubStage!.ApproversJson!)
                    ?? new List<ApproverInstanceDTO>()
                : new List<ApproverInstanceDTO>();

            // 先準備好 Id / Set，避免重複 ToString / 反覆列舉
            var employeeIdStr = employeeCompany.Employee.Id.ToString();
            var approverIdSet = approvers
                .Select(x => x.EmployeeId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .ToHashSet();

            // 3. 判斷是「本人簽」還是「代理簽」
            var employeeName = employeeCompany.Employee.Cname;

            // 本人就是關卡上的簽核人 → 直接用本人名稱
            if (!approverIdSet.Contains(employeeIdStr))
            {
                // 非本人，才去找代理設定
                var now = DateTime.Now;

                var agentSetting = await _context.Set<AgentSetting>()
                    .Include(x => x.Approver)
                    .Include(x => x.Agent)
                    .FirstOrDefaultAsync(
                        x => approverIdSet.Contains(x.Approver.Id.ToString())
                          && x.Agent.Id == employeeCompany.Employee.Id
                          && x.StartDate <= now
                          && (x.EndDate == null || x.EndDate >= now),
                        cancellationToken);

                if (agentSetting is not null)
                {
                    employeeName = $"{agentSetting.Agent.Name} 代理 {agentSetting.Approver.Name}";
                }
            }

            // 4. 組歷程要寫進去的簽核人 Json
            var id = _idGenerator.CreateId();

            var approverJson = JsonConvert.SerializeObject(new
            {
                EmployeeId = employeeCompany.Employee.Id,
                EmployeeName = employeeName,
                DepartmentId = employeeCompany.Department.Id,
                DepartmentName = employeeCompany.Department.DepartmentName,
                PositionId = employeeCompany.EmployeePosition.Id,
                PositionName = employeeCompany.EmployeePosition.PositionName,
            });

            // 5. 建立歷程
            var history = new WorkflowStageHistory(
                id,
                evt.Comment,
                evt.StageName,
                evt.ActionName,
                approverJson,
                evt.User,
                evt.WorkflowSubStage
            );

            evt.FormInstance.AddWorkflowStageHistory(history);
        }
    }
}
