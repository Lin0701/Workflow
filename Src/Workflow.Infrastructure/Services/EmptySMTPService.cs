using Microsoft.Extensions.Logging;
using System.Net.Mail;
using System.Web;

namespace Workflow.Infrastructure.Services
{
    public class EmptySMTPService : ISMTPService
    {
        private readonly ILogger<EmptySMTPService> _logger;

        public EmptySMTPService(
            ILogger<EmptySMTPService> logger
            )
        {
            this._logger = logger;
        }

        public bool Send(MailMessage message)
        {
            this._logger.LogInformation($"已發送Email, Subject:{message.Subject}");
            this._logger.LogInformation($"To:{string.Join(",", message.To.Select(x => x.Address))}");
            this._logger.LogInformation($"CC:{string.Join(",", message.CC.Select(x => x.Address))}");
            this._logger.LogInformation($"Bcc:{string.Join(",", message.Bcc.Select(x => x.Address))}");
            this._logger.LogInformation($"Body:{HttpUtility.HtmlDecode(message.Body)}");

            return true;
        }
    }
}
