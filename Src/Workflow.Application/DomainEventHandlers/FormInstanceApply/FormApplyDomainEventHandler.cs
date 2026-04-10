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
    public class FormApplyDomainEventHandler : INotificationHandler<FormInstanceApplyEvent>
    {
        private IWorkflowContext _context;
        private readonly ITeamPlusService _teamPlusService;
        private readonly ISMTPService _smtpService;
        private readonly IMessageLocalizerService _messageLocalizerService;
        private readonly ILogger<FormApplyDomainEventHandler> _logger;

        public FormApplyDomainEventHandler(
            IWorkflowContext context, 
            ITeamPlusService teamPlusService, 
            ISMTPService smtpService, 
            IMessageLocalizerService messageLocalizerService, 
            ILogger<FormApplyDomainEventHandler> logger)
        {
            _context = context;
            _teamPlusService = teamPlusService;
            _smtpService = smtpService;
            _messageLocalizerService = messageLocalizerService;
            _logger = logger;
        }

        public async Task Handle(FormInstanceApplyEvent evt, CancellationToken cancellationToken)
        {
            var nextStage = await _context.Set<WorkflowStageInstance>()
                .Include(x => x.WorkflowSubStageInstances)
                .FirstOrDefaultAsync(x => x.FormInstance == evt.FormInstance && x.StageOrder == evt.FormInstance.StageOrder, cancellationToken);

            if (nextStage is not null)
            {
                var nextSubStage = nextStage.WorkflowSubStageInstances
                    .Where(x => x.ReviewStatus == (int)ReviewStatusType.Pending)
                    .OrderBy(x => x.ReviewLevel)
                    .FirstOrDefault();

                if (nextSubStage is not null)
                {
                    var approvalRules = JsonConvert.DeserializeObject<List<ApproverInstanceDTO>>(nextSubStage.ApproversJson) ?? new List<ApproverInstanceDTO>();

                    if (approvalRules.Any())
                    {
                        var employeeIds = approvalRules.Select(x => int.Parse(x.EmployeeId)).ToList();

                        var approvers = await _context.Set<Employee>()
                            .Where(x => employeeIds.Contains(x.Id))
                            .ToListAsync(cancellationToken);

                        var subject = this._messageLocalizerService.GetString("ReviewNotice_MailSubject");
                        var body = this._messageLocalizerService.GetString("ReviewNotice_MailBody", evt.FormInstance.Id, evt.FormInstance.FormNo, evt.FormInstance.FormName);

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
