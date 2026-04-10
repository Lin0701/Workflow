namespace Workflow.Application.BackgroundServices
{
    public class JobExecutionContext
    {
        public Dictionary<string, object> Data { get; } = null!;

        public JobExecutionContext(Dictionary<string, object> data)
        {
            Data = data;
        }
    }
}
