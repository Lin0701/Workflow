using MediatR;

namespace Workflow.Application.Commands
{
    public class UpdateEmployeeRoleTypeCommand : IRequest<bool>
    {
        public string EmployeeId { get; set; } = null!;
        public List<string> RoleIds { get; set; } = new List<string>();
    }
}
