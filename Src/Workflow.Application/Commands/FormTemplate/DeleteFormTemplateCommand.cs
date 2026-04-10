using MediatR;

namespace Workflow.Application.Commands
{
    public class DeleteFormTemplateCommand : IRequest<bool>
    {
        public string FormTemplateId { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }
}

