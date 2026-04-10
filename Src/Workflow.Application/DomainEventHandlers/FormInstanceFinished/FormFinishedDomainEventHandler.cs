using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Data.Entity;
using System.Net.Mail;
using Workflow.Application.Commands;
using Workflow.Domain.Events;
using Workflow.Domain.Model;
using Workflow.Infrastructure.Services;
using Workflow.Resources;

namespace Workflow.Application.DomainEventHandlers.FormStatusChanged
{
    public class FormFinishedDomainEventHandler : INotificationHandler<FormInstanceFinishedEvent>
    {
        private IWorkflowContext _context;
        private readonly ITeamPlusService _teamPlusService;
        private readonly ISMTPService _smtpService;
        private readonly IMessageLocalizerService _messageLocalizerService;
        private readonly ILogger<FormFinishedDomainEventHandler> _logger;

        public FormFinishedDomainEventHandler(
            IWorkflowContext context, 
            ITeamPlusService teamPlusService, 
            ISMTPService smtpService, 
            IMessageLocalizerService messageLocalizerService, 
            ILogger<FormFinishedDomainEventHandler> logger)
        {
            _context = context;
            _teamPlusService = teamPlusService;
            _smtpService = smtpService;
            _messageLocalizerService = messageLocalizerService;
            _logger = logger;
        }

        public async Task Handle(FormInstanceFinishedEvent evt, CancellationToken cancellationToken)
        {
            var approver = await _context.Set<Employee>().FindAsync(evt.FormInstance.CRUser.Id);

            if (approver is not null)
            {
                var subject = this._messageLocalizerService.GetString("FinishedNotice_MailSubject");
                var body = this._messageLocalizerService.GetString("FinishedNotice_MailBody", evt.FormInstance.Id, evt.FormInstance.FormNo, evt.FormInstance.FormName);

                var message = new MailMessage();
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;

                if (_messageLocalizerService.GetEnvName() == "TIASDemo")
                {
                    message.CC.Add("pin-jyun.lin@tias.com.tw");
                }

                if (!string.IsNullOrEmpty(approver.Email))
                {
                    message.To.Add(approver.Email);
                }

                _smtpService.Send(message);
            }
        }
    }
}
