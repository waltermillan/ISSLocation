using Core.Services;
using Microsoft.Extensions.Options;

namespace API.Workers;

/// <summary>Asks for the ISS position every few seconds while the API is running.</summary>
public class IssTrackingWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<TrackingOptions> options,
    TimeProvider timeProvider,
    ILogger<IssTrackingWorker> logger) : BackgroundService
{
    private static readonly TimeSpan CleanUpInterval = TimeSpan.FromHours(1);
    private DateTimeOffset _nextCleanUp = DateTimeOffset.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.IntervalSeconds));
        try
        {
            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The application is shutting down.
        }
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            // The DbContext is scoped and this worker is a singleton, so each run needs its own scope.
            using var scope = scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IssTrackingService>();

            var result = await service.SyncAsync(cancellationToken);
            if (result == SyncResult.Failed)
                logger.LogWarning("The ISS position could not be read. It will be retried.");

            if (timeProvider.GetUtcNow() >= _nextCleanUp)
            {
                await service.CleanUpAsync(options.Value.RetentionDays, cancellationToken);
                _nextCleanUp = timeProvider.GetUtcNow() + CleanUpInterval;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // For example, the database is down. One failure must not stop the worker.
            logger.LogError(exception, "Unexpected error while tracking the ISS.");
        }
    }
}
