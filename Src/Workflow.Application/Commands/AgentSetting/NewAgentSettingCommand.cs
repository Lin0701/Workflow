using MediatR;

namespace Workflow.Application.Commands
{
    public class NewAgentSettingCommand : IRequest<long>
    {
        public string ApproverId { get; set; } = null!;
        public string AgentId { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<string> FormTemplateIds { get; set; } = null!;
        public string CRUserId { get; set; } = null!;
    }
}
