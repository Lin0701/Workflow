using Workflow.Application.BackgroundServices;

namespace WebApi.Infrastructure.BackgroundServices
{
    public class BackgroundTaskQueueHostedService : BackgroundService
    {
        private readonly ILogger<BackgroundTaskQueueHostedService> _logger;

        public BackgroundTaskQueueHostedService(IBackgroundTaskQueue taskQueue,
            ILogger<BackgroundTaskQueueHostedService> logger)
        {
            TaskQueue = taskQueue;
            _logger = logger;
        }

        public IBackgroundTaskQueue TaskQueue { get; }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                $"Background Task Queue Hosted Service is running.{Environment.NewLine}" +
                $"{Environment.NewLine}Tap W to add a work item to the " +
                $"background queue.{Environment.NewLine}");

            await BackgroundProcessing(stoppingToken);
        }

        private async Task BackgroundProcessing(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var workItem =
                    await TaskQueue.DequeueAsync(stoppingToken);

                try
                {
                    _ = workItem(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Error occurred executing {WorkItem}.", nameof(workItem));
                }
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Background Task Queue Hosted Service is stopping.");

            await base.StopAsync(stoppingToken);
        }
    }
}
