using Microsoft.Extensions.Logging;
using System.Net.Mail;

namespace Workflow.Infrastructure.Services
{
    public class EmptyTeamPlusService : ITeamPlusService
    {
        private readonly ILogger<EmptyTeamPlusService> _logger;

        public EmptyTeamPlusService(
            ILogger<EmptyTeamPlusService> logger
            )
        {
            this._logger = logger;
        }

        public Task<bool> SendMessageAsync(int employeeId, string message, CancellationToken cancellationToken = default(CancellationToken))
        {
            this._logger.LogInformation($"已發送TeamPlus, EmployeeId:{employeeId},  Message: {message}");
            return Task.FromResult(true);
        }
    }
}
