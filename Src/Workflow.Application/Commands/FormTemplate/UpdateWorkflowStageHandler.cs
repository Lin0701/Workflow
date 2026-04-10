using MediatR;
using Newtonsoft.Json;
using Workflow.Domain.Model;
using Workflow.Infrastructure;

namespace Workflow.Application.Commands
{
    public class UpdateWorkflowStageHandler : IRequestHandler<UpdateWorkflowStageCommand, bool>
    {
        private readonly WorkflowContext _context;

        public UpdateWorkflowStageHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateWorkflowStageCommand command, CancellationToken cancellationToken)
        {
            var mdUser = await _context.Set<User>().FindAsync(int.Parse(command.UserId))
                ?? throw new ArgumentNullException("查無此使用者！");

            var formTemplate = await _context.Set<FormTemplate>().FindAsync(long.Parse(command.FormTemplateId))
                ?? throw new ArgumentNullException("查無此表單模板"); ;

            var workflowJson = JsonConvert.SerializeObject(command.WorkflowBranchs);

            formTemplate.AddWorkflowJson(mdUser, workflowJson);

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
