using Microsoft.Extensions.Logging;

namespace Workflow.Infrastructure.Services
{
    public class TeamPlusService : ITeamPlusService
    {
        private readonly int _channel;
        private readonly ILogger<TeamPlusService> _logger;
        private readonly ITeamPlusClient _client;


        public TeamPlusService(
            int channel,
            ILogger<TeamPlusService> logger,
            ITeamPlusClient client
            )
        {
            this._channel = channel;
            this._logger = logger;
            this._client = client;
        }

        public async Task<bool> SendMessageAsync(int employeeId, string message, CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                var result = await this._client.SendMessageAsync(this._channel, employeeId, message, cancellationToken);
                this._logger.LogInformation($"TeamPlus發送完成. EmployeeId:{employeeId} Message: {message} IsSuccess:{result.IsSuccess} Description:{result.Description} ErrorCode:{result.ErrorCode} FileName:{result.FileName} BatchID:{result.BatchID}");

                return result.IsSuccess;
            }
            catch (Exception err)
            {
                this._logger.LogError(err, err.Message);
            }

            return false;
        }
    }
}
