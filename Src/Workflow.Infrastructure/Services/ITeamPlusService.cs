using System.Net.Mail;

namespace Workflow.Infrastructure.Services
{
    public interface ITeamPlusService
    {
        Task<bool> SendMessageAsync(int employeeId, string message, CancellationToken cancellationToken = default(CancellationToken));
    }
}
