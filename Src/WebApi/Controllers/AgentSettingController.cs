using Workflow.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace WebApi.Controllers
{
    public class AgentSettingController : Controller
    {
        private readonly IMediator _mediator;

        public AgentSettingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 新增代理人
        /// </summary>
        /// <returns></returns>
        [Route("newagentsetting")]
        [HttpPost]
        [OpenApiOperation("NewAgentSetting")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> NewAgentSettingAsync([FromBody] NewAgentSettingCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<NewAgentSettingCommand, long>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 刪除代理人
        /// </summary>
        /// <returns></returns>
        [Route("deleteagentsetting")]
        [HttpPost]
        [OpenApiOperation("DeleteAgentSetting")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAgentSettingAsync([FromBody] DeleteAgentSettingCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<DeleteAgentSettingCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }
    }
}
