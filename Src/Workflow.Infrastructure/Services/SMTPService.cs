using Microsoft.Extensions.Logging;
using System.Net.Mail;

namespace Workflow.Infrastructure.Services
{
    public class SMTPService : ISMTPService
    {
        private readonly ILogger<SMTPService> _logger;
        public readonly MailSetting _mailSetting;

        public SMTPService(
            ILogger<SMTPService> logger,
            MailSetting mailSetting
            )
        {
            this._logger = logger;
            this._mailSetting = mailSetting;
        }

        public bool Send(MailMessage message)
        {
            var result = true;

            try
            {
                using (var smtp = new SmtpClient(this._mailSetting.SmtpHost, this._mailSetting.SmtpPort))
                {
                    message.From = new MailAddress(this._mailSetting.MailFrom);

                    if (!string.IsNullOrWhiteSpace(this._mailSetting.MailTo))
                    {
                        message.To.Add(this._mailSetting.MailTo);
                    }

                    if (!string.IsNullOrWhiteSpace(this._mailSetting.MailCC))
                    {
                        message.CC.Add(this._mailSetting.MailCC);
                    }

                    if (!string.IsNullOrWhiteSpace(this._mailSetting.MailBcc))
                    {
                        message.Bcc.Add(this._mailSetting.MailBcc);
                    }

                    smtp.Send(message);

                    this._logger.LogInformation($"已發送Email, Subject:{message.Subject}");
                    this._logger.LogInformation($"To:{string.Join(",", message.To.Select(x => x.Address))}");
                    this._logger.LogInformation($"CC:{string.Join(",", message.CC.Select(x => x.Address))}");
                    this._logger.LogInformation($"Bcc:{string.Join(",", message.Bcc.Select(x => x.Address))}");
                }
            }
            catch (Exception err)
            {
                result = false;
                this._logger.LogError(err, err.Message);
            }

            return result;
        }
    }
}
