using Microsoft.Extensions.DependencyInjection;

namespace Workflow.Application.BackgroundServices
{
    public class BackgroundTask : IBackgroundTask
    {
        // refer implementation to https://docs.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-6.0&tabs=visual-studio#queued-background-tasks
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public BackgroundTask(IBackgroundTaskQueue backgroundTaskQueue,
            IServiceScopeFactory serviceScopeFactory)
        {
            _backgroundTaskQueue = backgroundTaskQueue;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async ValueTask AddAsync<TJob>(CancellationToken cancellationToken = default)
            where TJob : ITaskJob
        {
            await AddAsync<TJob>(new Dictionary<string, object>(), cancellationToken);
        }

        public async ValueTask AddAsync<TJob>(Dictionary<string, object> data, CancellationToken cancellationToken = default)
            where TJob : ITaskJob
        {
            if (data == null)
                throw new ArgumentNullException(nameof(Buffer));

            await _backgroundTaskQueue.QueueBackgroundWorkItemAsync(async (stoppingToken) =>
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var executionContext = new JobExecutionContext(data);

                    var job = scope.ServiceProvider.GetService<TJob>();
                    await job!.ExecuteAsync(executionContext, cancellationToken);
                }
            });
        }
    }
}
