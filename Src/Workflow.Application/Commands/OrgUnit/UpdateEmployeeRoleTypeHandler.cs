using IdGen;
using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class UpdateEmployeeRoleTypeHandler : IRequestHandler<UpdateEmployeeRoleTypeCommand, bool>
    {
        private readonly WorkflowContext _context;

        public UpdateEmployeeRoleTypeHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateEmployeeRoleTypeCommand command, CancellationToken cancellationToken)
        {
            var employee = await _context.Set<Employee>().FindAsync(int.Parse(command.EmployeeId));

            if (employee is not null)
            {
                var roleTypes = _context.Set<RoleType>().Where(x => x.Employees.Contains(employee)).ToList();

                foreach (var item in roleTypes)
                {
                    employee.RoleTypes.Remove(item);
                }

                var newRoleType = _context.Set<RoleType>().Where(x => command.RoleIds.Contains(x.Id.ToString())).ToList();

                newRoleType.ForEach(x => employee.RoleTypes.Add(x));

                await this._context.SaveEntitiesAsync(cancellationToken);
            }

            return true;
        }
    }
}
