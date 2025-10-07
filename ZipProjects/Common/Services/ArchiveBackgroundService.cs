using Application.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Common.Services
{
    public class ArchiveBackgroundService : BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;

        public ArchiveBackgroundService(IBackgroundTaskQueue taskQueue)
        {
            _taskQueue = taskQueue;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var workItem = await _taskQueue.DequeueAsync(stoppingToken);
                    
                    await workItem(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    
                }
            }
        }
    }
}