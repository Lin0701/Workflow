using IdGen;
using MediatR;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class UpdateFormTemplateHandler : IRequestHandler<UpdateFormTemplateCommand, bool>
    {
        private readonly WorkflowContext _context;

        public UpdateFormTemplateHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var mdUser = await _context.Set<User>().FindAsync(int.Parse(command.UserId)) 
                ?? throw new ArgumentNullException("查無此使用者！");

            var department = await _context.Set<Department>().FindAsync(int.Parse(command.DepartmentId))
                ?? throw new ArgumentNullException("查無此單位！"); ;

            var formTemplate = await _context.Set<FormTemplate>().FindAsync(long.Parse(command.FormTemplateId))
                ?? throw new ArgumentNullException("查無此表單模板！");

            formTemplate.Update(command.FormTemplateName,
                command.Description,
                command.Version,
                command.Status,
                department,
                mdUser);

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
