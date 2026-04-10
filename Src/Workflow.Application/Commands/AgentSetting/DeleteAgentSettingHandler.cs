using Workflow.Domain.Model;
using Workflow.Infrastructure;
using MediatR;

namespace Workflow.Application.Commands
{
    public class DeleteAgentSettingHandler : IRequestHandler<DeleteAgentSettingCommand, bool>
    {
        private readonly WorkflowContext _context;

        public DeleteAgentSettingHandler(WorkflowContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteAgentSettingCommand command, CancellationToken cancellationToken)
        {
            var agentSetting = await _context.Set<AgentSetting>().FindAsync(long.Parse(command.AgentSettingId))
                ?? throw new ArgumentNullException("查無此代理人設定");

            var user = await _context.Set<User>().FindAsync(int.Parse(command.UserId))
                ?? throw new ArgumentNullException("查無此使用者");

            if (agentSetting is not null)
            {
                agentSetting.Delete(user);
            }

            await _context.SaveEntitiesAsync(cancellationToken);

            return true;
        }
    }
}
