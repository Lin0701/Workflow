using Workflow.Domain.Model;
using Workflow.Infrastructure;
using IdGen;
using MediatR;
using Newtonsoft.Json;

namespace Workflow.Application.Commands
{
    public class NewAgentSettingHandler : IRequestHandler<NewAgentSettingCommand, long>
    {
        private readonly WorkflowContext _context;
        private readonly IdGenerator _idGenerator;

        public NewAgentSettingHandler(WorkflowContext context, IdGenerator idGenerator)
        {
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<long> Handle(NewAgentSettingCommand command, CancellationToken cancellationToken)
        {
            var approver = await _context.Set<User>().FindAsync(int.Parse(command.ApproverId))
                ?? throw new ArgumentNullException("查無此簽核人");

            var agent = await _context.Set<User>().FindAsync(int.Parse(command.AgentId))
                ?? throw new ArgumentNullException("查無此代理人"); ;

            var crUser = await _context.Set<User>().FindAsync(int.Parse(command.CRUserId))
                ?? throw new ArgumentNullException("查無此使用者"); ;

            var id = _idGenerator.CreateId();

            var formTempalteIdsJson = JsonConvert.SerializeObject(command.FormTemplateIds);

            var startDate = command.StartDate.Date;
            var endDate = command.EndDate.Date.AddDays(1);

            var agentSetting = new AgentSetting(id, approver, agent, command.Reason ?? "", formTempalteIdsJson, startDate, endDate, crUser);

            await _context.AddAsync(agentSetting);

            await _context.SaveEntitiesAsync(cancellationToken);

            return agentSetting.Id;
        }
    }
}
