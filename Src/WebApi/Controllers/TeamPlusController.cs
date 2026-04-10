using Workflow.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TeamPlusController : ControllerBase
    {
        public TeamPlusController()
        {
        }

        /// <summary>
        /// µo°e°T®§
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        [HttpPost]
        [Route("page")]
        [OpenApiOperation("SendMessage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDataWithPageAsync([FromServices] ITeamPlusService service, int employeeId, string message, CancellationToken cancellationToken)
        {
            var result = await service.SendMessageAsync(employeeId, message, cancellationToken);
            return Ok(result);
        }
    }
}