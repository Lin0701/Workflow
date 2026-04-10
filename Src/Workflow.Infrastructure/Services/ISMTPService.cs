using System.Net.Mail;

namespace Workflow.Infrastructure.Services
{
    public interface ISMTPService
    {
        bool Send(MailMessage message);
    }
}
