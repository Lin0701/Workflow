using MediatR;

namespace Workflow.Application.Commands
{
    public class ResetReviewHistoryCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public string FormInstanceId { get; set; } = null!;
    }
}

