namespace Workflow.Application.BackgroundServices
{
    public interface ITaskJob
    {
        ValueTask ExecuteAsync(JobExecutionContext executionContext, CancellationToken cancellationToken = default);
    }
}
