using Workflow.Application.Queries;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace WebApi.Controllers
{
    public class ReportController : Controller
    {
        [Route("getfielddata")]
        [HttpPost]
        [OpenApiOperation("GetFieldData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFieldDataAsync([FromServices] IReportQueries reportQueries, string forminstanceId, int groupSort)
        {
            var result = await reportQueries.GetFieldDataAsync(forminstanceId, groupSort);

            return Ok(result);
        }

        [Route("gettabledata")]
        [HttpPost]
        [OpenApiOperation("GetTableData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTableDataAsync([FromServices] IReportQueries reportQueries, string forminstanceId, int groupSort)
        {
            var result = await reportQueries.GetTableDataAsync(forminstanceId, groupSort);

            return Ok(result);
        }

        [Route("getreviewhistorydata")]
        [HttpPost]
        [OpenApiOperation("GetReviewHistoryData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetReviewHistoryDataAsync([FromServices] IReportQueries reportQueries, string formInstanceId)
        {
            var result = await reportQueries.GetReviewDataAsync(formInstanceId);

            return Ok(result);
        }
    }
}
