using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Mail;
using Workflow.Application.Commands;
using Workflow.Domain.Events;
using Workflow.Domain.Model;
using Workflow.Infrastructure.Services;
using Workflow.Resources;

namespace Workflow.Application.DomainEventHandlers.FormStatusChanged
{
    public class FormRejectDomainEventHandler : INotificationHandler<FormInstanceRejectedEvent>
    {
        private IWorkflowContext _context;
        private readonly ITeamPlusService _teamPlusService;
        private readonly ISMTPService _smtpService;
        private readonly IMessageLocalizerService _messageLocalizerService;
        private readonly ILogger<FormRejectDomainEventHandler> _logger;

        public FormRejectDomainEventHandler(
            IWorkflowContext context, 
            ITeamPlusService teamPlusService, 
            ISMTPService smtpService, 
            IMessageLocalizerService messageLocalizerService, 
            ILogger<FormRejectDomainEventHandler> logger)
        {
            _context = context;
            _teamPlusService = teamPlusService;
            _smtpService = smtpService;
            _messageLocalizerService = messageLocalizerService;
            _logger = logger;
        }

        public async Task Handle(FormInstanceRejectedEvent evt, CancellationToken cancellationToken)
        {
            var applyer = evt.FormInstance.CRUser;
            var employee = await _context.Set<Employee>().FirstOrDefaultAsync(x => x.Id == applyer.Id);

            var subject = this._messageLocalizerService.GetString("RejectNotice_MailSubject");
            var body = this._messageLocalizerService.GetString("RejectNotice_MailBody", evt.FormInstance.Id, evt.FormInstance.FormNo, evt.FormInstance.FormName);

            var message = new MailMessage();
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            if (_messageLocalizerService.GetEnvName() == "TIASDemo")
            {
                message.CC.Add("pin-jyun.lin@tias.com.tw");
            }

            if (employee is not null && !string.IsNullOrEmpty(employee.Email))
            {
                message.To.Add(employee.Email);

                _smtpService.Send(message);
            }
        }
    }
}
