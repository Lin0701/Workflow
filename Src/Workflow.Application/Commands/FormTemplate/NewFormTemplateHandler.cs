using IdGen;
using MediatR;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class NewFormTemplateHandler : IRequestHandler<NewFormTemplateCommand, long>
    {
        private readonly WorkflowContext _context;
        private readonly IdGenerator _idGenerator;

        public NewFormTemplateHandler(WorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<long> Handle(NewFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var crUser = await _context.Set<User>().FindAsync(int.Parse(command.UserId)) 
                ?? throw new ArgumentNullException("查無此使用者！");

            var department = await _context.Set<Department>().FindAsync(int.Parse(command.DepartmentId))
                ?? throw new ArgumentNullException("查無此單位！"); ;

            var id = _idGenerator.CreateId();

            var formTemplate = new FormTemplate(
                id,
                command.FormTemplateName,
                command.Description,
                command.Version,
                command.Status,
                department,
                crUser
            );

            await _context.Set<FormTemplate>().AddAsync(formTemplate, cancellationToken);

            await _context.SaveEntitiesAsync(cancellationToken);

            return formTemplate.Id;
        }
    }
}
