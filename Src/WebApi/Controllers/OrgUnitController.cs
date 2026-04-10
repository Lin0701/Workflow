using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Workflow.Application.Commands;

namespace WebApi.Controllers
{
    public class OrgUnitController : Controller
    {
        private readonly IMediator _mediator;

        public OrgUnitController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 編輯人員角色
        /// </summary>
        /// <returns></returns>
        [Route("updateemployeeroletype")]
        [HttpPost]
        [OpenApiOperation("UpdateEmployeeRoleType")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeRoleTypeAsync([FromBody] UpdateEmployeeRoleTypeCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<UpdateEmployeeRoleTypeCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 編輯單位Icon
        /// </summary>
        /// <returns></returns>
        [Route("updatedepartmenticon")]
        [HttpPost]
        [OpenApiOperation("UpdateDepartmentIcon")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDepartmentIconAsync([FromBody] UpdateDepartmentIconCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<UpdateDepartmentIconCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }
    }
}
