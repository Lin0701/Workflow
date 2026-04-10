using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Workflow.Application.Commands;
using Workflow.Application.Queries;
using Workflow.Application.Queries.Models;
using Workflow.Application.Queries.QueryParameters;

namespace WebApi.Controllers
{
    public class FormInstanceController : Controller
    {
        private readonly IMediator _mediator;


        public FormInstanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 取得搜尋條件表單
        /// </summary>
        /// <param name="formDataQueries"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("getworkflowstagedata")]
        [HttpPost]
        [OpenApiOperation("GetWorkflowStageData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWorkflowStageDataAsync([FromServices] IFormInstanceQueries formInstanceQueries, string formTemplateId, string brunchName, string userId, CancellationToken cancellationToken)
        {
            var result = await formInstanceQueries.GetWorkflowStageDataAsync(formTemplateId, brunchName, userId, cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// 取得待簽核表單
        /// </summary>
        /// <param name="formDataQueries"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("getreviewdata")]
        [HttpPost]
        [OpenApiOperation("GetReviewData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetReviewDataAsync([FromServices] IFormInstanceQueries formInstanceQueries, string formName, string departmentId, string userId, CancellationToken cancellationToken)
        {
            var result = await formInstanceQueries.GetReviewDataAsync(formName, departmentId, userId, cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// 新增表單實例
        /// </summary>
        /// <returns></returns>
        [Route("newforminstance")]
        [HttpPost]
        [OpenApiOperation("NewFormInstance")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> NewFormInstanceAsync([FromBody] NewFormInstanceCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<NewFormInstanceCommand, long>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 新增表單實例
        /// </summary>
        /// <returns></returns>
        [Route("editforminstance")]
        [HttpPost]
        [OpenApiOperation("EditFormInstance")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EditFormInstanceAsync([FromBody] EditFormInstanceCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<EditFormInstanceCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok(commandResult);
        }

        /// <summary>
        /// 簽核流程
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("reviewforminstance")]
        [HttpPut]
        [OpenApiOperation("ReviewFormInstance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReviewFormInstanceAsync([FromBody] ReviewFormInstanceCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<ReviewFormInstanceCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok();
        }

        /// <summary>
        /// 歷程清稿
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("resetreviewhistory")]
        [HttpPut]
        [OpenApiOperation("ResetReviewHistory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResetReviewHistoryAsync([FromBody] ResetReviewHistoryCommand command, CancellationToken cancellationToken)
        {
            var commandRequest = new IdentifiedCommand<ResetReviewHistoryCommand, bool>(command, Guid.NewGuid());
            var commandResult = await _mediator.Send(commandRequest, cancellationToken);

            return Ok();
        }
    }
}
