using IdGen;
using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class UpdateDepartmentIconHandler : IRequestHandler<UpdateDepartmentIconCommand, bool>
    {
        private readonly WorkflowContext _context;

        public UpdateDepartmentIconHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateDepartmentIconCommand command, CancellationToken cancellationToken)
        {
            var orgUnit = await _context.Set<OrgUnit>().FirstOrDefaultAsync(x => x.Department.Id == int.Parse(command.DepartmentId));

            if (orgUnit is not null)
            {
                orgUnit.UpdateIcon(command.Icon, command.Color);

                await this._context.SaveEntitiesAsync(cancellationToken);
            }

            return true;
        }
    }
}
