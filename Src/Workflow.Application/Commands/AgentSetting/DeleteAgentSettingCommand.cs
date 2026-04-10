using MediatR;

namespace Workflow.Application.Commands
{
    public class DeleteAgentSettingCommand : IRequest<bool>
    {
        public string AgentSettingId { get; set; } = null!;

        public string UserId { get; set; } = null!;
    }
}
