using Workflow.Domain.Events;
using Workflow.Domain.Model;
using IdGen;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Workflow.Application.DomainEventHandlers.FormStatusChanged
{
    public class LogWhenFormInstanceCanceledDomainEventHandler : INotificationHandler<FormInstanceCanceledEvent>
    {
        private IWorkflowContext _context;
        private IdGenerator _idGenerator;

        public LogWhenFormInstanceCanceledDomainEventHandler(IWorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task Handle(FormInstanceCanceledEvent evt, CancellationToken cancellationToken)
        {
            var employeeCompanies = await _context.Set<EmployeeCompany>()
                .Include(x => x.Employee)
                .Include(x => x.Department)
                .Include(x => x.EmployeePosition)
                .Where(x => x.Employee.Id == evt.User.Id && x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken) ?? throw new ArgumentNullException("查無此簽核人員");

            var id = _idGenerator.CreateId();

            var approverJson = JsonConvert.SerializeObject(new
            {
                EmployeeId = employeeCompanies.Employee.Id,
                EmployeeName = employeeCompanies.Employee.Cname,
                DepartmentId = employeeCompanies.Department.Id,
                employeeCompanies.Department.DepartmentName,
                PositionId = employeeCompanies.EmployeePosition.Id,
                employeeCompanies.EmployeePosition.PositionName,
            });

            var history = new WorkflowStageHistory(id, evt.Comment, evt.StageName, evt.ActionName, approverJson, evt.User, evt.WorkflowSubStage);

            evt.FormInstance.AddWorkflowStageHistory(history);
        }
    }
}
