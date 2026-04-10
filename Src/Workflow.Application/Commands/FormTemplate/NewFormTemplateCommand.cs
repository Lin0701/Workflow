using MediatR;

namespace Workflow.Application.Commands
{
    public class NewFormTemplateCommand : IRequest<long>
    {
        public string FormTemplateName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Version { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public int Status { get; set; }
    }
}

