using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Workflow.Application.Commands;

namespace WebApi.Controllers
{
    public class FormTemplateController : Controller
    {
        private readonly IMediator _mediator;


        public FormTemplateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 新增表單模板
        /// </summary>
        /// <returns></returns>
        [Route("newformtemplate")]
        [HttpPost]
        [OpenApiOperation("NewFormTemplate")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> NewFormTemplateAsync([FromBody] NewFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<NewFormTemplateCommand, long>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 編輯表單模板
        /// </summary>
        /// <returns></returns>
        [Route("updateformtemplate")]
        [HttpPost]
        [OpenApiOperation("UpdateFormTemplate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateFormTemplateAsync([FromBody] UpdateFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<UpdateFormTemplateCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok();
        }

        /// <summary>
        /// 刪除表單模板
        /// </summary>
        /// <returns></returns>
        [Route("deleteformtemplate")]
        [HttpDelete]
        [OpenApiOperation("DeleteFormTemplate")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFormTemplateAsync([FromBody] DeleteFormTemplateCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<DeleteFormTemplateCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 編輯欄位模板
        /// </summary>
        /// <returns></returns>
        [Route("updatefieldtemplate")]
        [HttpPost]
        [OpenApiOperation("UpdateFieldTemplate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateFieldTemplateAsync([FromBody] UpdateFieldTemplateCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<UpdateFieldTemplateCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok();
        }

        /// <summary>
        /// 編輯流程關卡
        /// </summary>
        /// <returns></returns>
        [Route("updateworkflowstage")]
        [HttpPost]
        [OpenApiOperation("UpdateWorkflowStage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateWorkflowStageAsync([FromBody] UpdateWorkflowStageCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<UpdateWorkflowStageCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok();
        }

    }
}
