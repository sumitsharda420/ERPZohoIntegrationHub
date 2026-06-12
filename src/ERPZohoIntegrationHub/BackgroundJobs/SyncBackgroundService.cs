using ERPZohoIntegrationHub.Configuration;
using ERPZohoIntegrationHub.Services;
using Microsoft.Extensions.Options;

namespace ERPZohoIntegrationHub.BackgroundJobs;

public class SyncBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SyncSettings _syncSettings;
    private readonly ILogger<SyncBackgroundService> _logger;

    public SyncBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<SyncSettings> syncSettings,
        ILogger<SyncBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _syncSettings = syncSettings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Sync background service started. Interval: {IntervalMinutes} minutes.",
            _syncSettings.IntervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var syncService = scope.ServiceProvider.GetRequiredService<ISyncService>();
                await syncService.RunScheduledSyncAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during scheduled sync cycle.");
            }

            await Task.Delay(TimeSpan.FromMinutes(_syncSettings.IntervalMinutes), stoppingToken);
        }
    }
}
