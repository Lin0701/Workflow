using Workflow.Application.Commands;
using FluentValidation;

namespace Workflow.Application.Validations
{
    public class DeleteAgentSettingCommandValidator : AbstractValidator<DeleteAgentSettingCommand>
    {
        public DeleteAgentSettingCommandValidator()
        {
            RuleFor(c => c.AgentSettingId)
               .NotEmpty()
               .WithName("代理人設定索引");

            RuleFor(c => c.UserId)
               .NotEmpty()
               .WithName("使用者");
        }
    }
}
