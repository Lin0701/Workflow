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
    public class FormReturnDomainEventHandler : INotificationHandler<FormInstanceReturnEvent>
    {
        private IWorkflowContext _context;
        private readonly ITeamPlusService _teamPlusService;
        private readonly ISMTPService _smtpService;
        private readonly IMessageLocalizerService _messageLocalizerService;
        private readonly ILogger<FormReturnDomainEventHandler> _logger;

        public FormReturnDomainEventHandler(
            IWorkflowContext context, 
            ITeamPlusService teamPlusService, 
            ISMTPService smtpService, 
            IMessageLocalizerService messageLocalizerService, 
            ILogger<FormReturnDomainEventHandler> logger)
        {
            _context = context;
            _teamPlusService = teamPlusService;
            _smtpService = smtpService;
            _messageLocalizerService = messageLocalizerService;
            _logger = logger;
        }

        public async Task Handle(FormInstanceReturnEvent evt, CancellationToken cancellationToken)
        {
            var stage = await _context.Set<WorkflowStageInstance>()
                .Include(x => x.WorkflowSubStageInstances)
                .FirstOrDefaultAsync(x => x.FormInstance == evt.FormInstance && x.StageOrder == evt.FormInstance.StageOrder, cancellationToken);

            if (stage is not null)
            {
                var subStage = stage.WorkflowSubStageInstances
                    .Where(x => x.ReviewStatus == (int)ReviewStatusType.Pending)
                    .OrderBy(x => x.ReviewLevel)
                    .FirstOrDefault();

                if (subStage is not null)
                {
                    var approver = JsonConvert.DeserializeObject<List<ApproverInstanceDTO>>(subStage.ApproversJson) ?? new List<ApproverInstanceDTO>();

                    if (approver.Any())
                    {
                        var employeeIds = approver.Select(x => int.Parse(x.EmployeeId)).ToList();

                        var approvers = await _context.Set<Employee>()
                            .Where(x => employeeIds.Contains(x.Id))
                            .ToListAsync(cancellationToken);

                        var subject = this._messageLocalizerService.GetString("ReturnNotice_MailSubject");
                        var body = this._messageLocalizerService.GetString("ReturnNotice_MailBody", evt.FormInstance.Id, evt.FormInstance.FormNo, evt.FormInstance.FormName);

                        var message = new MailMessage();
                        message.Subject = subject;
                        message.Body = body;
                        message.IsBodyHtml = true;

                        if (_messageLocalizerService.GetEnvName() == "TIASDemo")
                        {
                            message.CC.Add("pin-jyun.lin@tias.com.tw");
                        }

                        foreach (var item in approvers)
                        {
                            if (!string.IsNullOrEmpty(item.Email))
                            {
                                message.To.Add(item.Email);
                            }
                        }

                        _smtpService.Send(message);
                    }
                }
            }
        }
    }
}
