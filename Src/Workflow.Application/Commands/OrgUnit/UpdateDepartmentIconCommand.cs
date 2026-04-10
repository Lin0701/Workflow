using MediatR;

namespace Workflow.Application.Commands
{
    public class UpdateDepartmentIconCommand : IRequest<bool>
    {
        public string DepartmentId { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string Color { get; set; } = null!;
    }
}
