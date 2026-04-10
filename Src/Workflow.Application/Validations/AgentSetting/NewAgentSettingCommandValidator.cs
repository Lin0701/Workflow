using FluentValidation;
using Workflow.Application.Commands;
using Workflow.Domain.Model;

namespace Workflow.Application.Validations
{
    public class NewAgentSettingCommandValidator : AbstractValidator<NewAgentSettingCommand>
    {
        public NewAgentSettingCommandValidator(IWorkflowContext dbContext)
        {
            RuleFor(c => c.ApproverId)
               .NotEmpty()
               .WithName("簽核人");

            RuleFor(c => c.AgentId)
               .NotEmpty()
               .WithName("代理人");

            RuleFor(c => c.CRUserId)
               .NotEmpty()
               .WithName("建立人員");

            RuleFor(c => c)
                .Custom((c, context) =>
                {
                    if (c.ApproverId == c.AgentId)
                    {
                        context.AddFailure(nameof(NewAgentSettingCommand.AgentId), "無法選擇自己為代理人");
                    }
                });
        }
    }
}
