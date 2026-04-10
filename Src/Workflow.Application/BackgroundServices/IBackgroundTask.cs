namespace Workflow.Application.BackgroundServices
{
    public interface IBackgroundTask
    {
        ValueTask AddAsync<TJob>(CancellationToken cancellationToken = default)
            where TJob : ITaskJob;

        ValueTask AddAsync<TJob>(Dictionary<string, object> data, CancellationToken cancellationToken = default)
            where TJob : ITaskJob;
    }
}
