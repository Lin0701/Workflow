using MediatR;

namespace Workflow.Application.Commands
{
    public class UpdateFormTemplateCommand : IRequest<bool>
    {
        public string FormTemplateId { get; set; } = null!;
        public string FormTemplateName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Version { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public int Status { get; set; }
    }
}

