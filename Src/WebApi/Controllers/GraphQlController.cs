using GraphQL;
using GraphQL.NewtonsoftJson;
using GraphQL.Types;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json.Linq;
using NSwag.Annotations;

namespace WebApi.Controllers
{
    [Route("api/graphql")]
    [ApiController]
    public class GraphQlController : Controller
    {
        IDocumentExecuter executer;
        ISchema schema;
        static DocumentWriter writer = new(true);

        public GraphQlController(ISchema schema, IDocumentExecuter executer)
        {
            this.schema = schema;
            this.executer = executer;
        }

        /// <summary>
        /// 查詢數據
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <param name="body">查詢參數</param>
        [HttpPost]
        [OpenApiOperation("GraphQl")]
        public Task Post(
            [BindRequired, FromBody] PostBody body,
            CancellationToken cancellation)
        {
            //允許同步呼叫，.net core 3.0之後預設不允許使用同步呼叫
            var syncIOFeature = HttpContext.Features.Get<IHttpBodyControlFeature>();
            if (syncIOFeature != null)
            {
                syncIOFeature.AllowSynchronousIO = true;
            }

            return Execute(body.Query, body.OperationName, body.Variables, cancellation);
        }

        public class PostBody
        {
            public string? OperationName;
            public string Query = null!;
            public JObject? Variables;
        }

        //[HttpGet]
        //public Task Get(
        //    [FromQuery] string query,
        //    [FromQuery] string? variables,
        //    [FromQuery] string? operationName,
        //    CancellationToken cancellation)
        //{
        //    var jObject = ParseVariables(variables);
        //    return Execute(query, operationName, jObject, cancellation);
        //}

        async Task Execute(string query,
            string? operationName,
            JObject? variables,
            CancellationToken cancellation)
        {
            ExecutionOptions options = new()
            {
                Schema = schema,
                Query = query,
                OperationName = operationName,
                Inputs = variables?.ToInputs(),
                CancellationToken = cancellation,
#if (DEBUG)
                ThrowOnUnhandledException = true,
                EnableMetrics = true,
#endif
            };
            var executeAsync = await executer.ExecuteAsync(options);

            await writer.WriteAsync(Response.Body, executeAsync, cancellation);
        }

        static JObject? ParseVariables(string? variables)
        {
            if (variables is null)
            {
                return null;
            }

            try
            {
                return JObject.Parse(variables);
            }
            catch (Exception exception)
            {
                throw new("Could not parse variables.", exception);
            }
        }
    }
}
