using MediatR;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class DeleteFormTemplateHandler : IRequestHandler<DeleteFormTemplateCommand, bool>
    {
        private readonly WorkflowContext _context;

        public DeleteFormTemplateHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var mdUser = await _context.Set<User>().FindAsync(int.Parse(command.UserId)) 
                ?? throw new ArgumentNullException("查無此使用者！");

            var formTemplate = await _context.Set<FormTemplate>().FindAsync(long.Parse(command.FormTemplateId))
                ?? throw new ArgumentNullException("查無此表單模板！");

            formTemplate.Delete(mdUser);

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
