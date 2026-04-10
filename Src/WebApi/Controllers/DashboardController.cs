using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Workflow.Application.Commands;
using Workflow.Application.Queries;
using Workflow.Domain.Model;

namespace WebApi.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IMediator _mediator;

        public DashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 取得當月案件平均簽核時間
        /// </summary>
        /// <returns></returns>
        [Route("getaveragetimedata")]
        [HttpPost]
        [OpenApiOperation("GetAverageTimeData")]
        [ProducesResponseType(typeof(Dictionary<string, object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAverageTimeDataAsync([FromServices] IDashboardQueries dashboardQueries, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetAverageTimeDataAsync(cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// 取得節省紙張數量
        /// </summary>
        /// <returns></returns>
        [Route("getsavepaperdata")]
        [HttpPost]
        [OpenApiOperation("GetSavePaperData")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSavePaperDataAsync([FromServices] IDashboardQueries dashboardQueries, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetSavePaperDataAsync(cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// 取得待簽核案件數量
        /// </summary>
        /// <returns></returns>
        [Route("getpendingreviewdata")]
        [HttpPost]
        [OpenApiOperation("GetPendingReviewData")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPendingReviewDataAsync([FromServices] IDashboardQueries dashboardQueries, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetPendingReviewDataAsync(cancellationToken);

            return Ok(result);
        }

        /// 取得搜尋條件表單
        /// </summary>
        /// <param name="formDataQueries"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("getstaycasedata")]
        [HttpPost]
        [OpenApiOperation("GetStayCaseData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStayCaseDataAsync([FromServices] IDashboardQueries dashboardQueries, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetStayCaseDataAsync(cancellationToken);

            return Ok(result);
        }

        /// 取得各部門案件數占比
        /// </summary>
        /// <param name="formDataQueries"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("getdeptcasedata")]
        [HttpPost]
        [OpenApiOperation("GetDeptCaseData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDeptCaseDataAsync([FromServices] IDashboardQueries dashboardQueries, DateTime date, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetDeptCaseDataAsync(date, cancellationToken);

            return Ok(result);
        }

        /// 取得各部門案件數占比
        /// </summary>
        /// <param name="formDataQueries"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Route("getavgdata")]
        [HttpPost]
        [OpenApiOperation("GetAvgData")]
        [ProducesResponseType(typeof(IEnumerable<Dictionary<string, object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAvgDataAsync([FromServices] IDashboardQueries dashboardQueries, DateTime date, CancellationToken cancellationToken)
        {
            var result = await dashboardQueries.GetAvgDataAsync(date, cancellationToken);

            return Ok(result);
        }
    }
}
