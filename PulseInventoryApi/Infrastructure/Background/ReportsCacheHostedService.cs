using Microsoft.Extensions.Caching.Memory;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Infrastructure.Background;

public class ReportsCacheHostedService : BackgroundService
{
    private readonly IMemoryCache _cache;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ReportsCacheHostedService> _logger;

    public ReportsCacheHostedService(IMemoryCache cache, IServiceProvider serviceProvider, ILogger<ReportsCacheHostedService> logger)
    {
        _cache = cache;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var reports = scope.ServiceProvider.GetRequiredService<IReportsService>();

                var rows = await reports.GetLowStockProductsDapperAsync(5);
                _cache.Set("reports:low-stock:5", rows, TimeSpan.FromMinutes(10));

                _logger.LogInformation("Reports cache refreshed: low-stock rows={Count}", rows.Count);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Reports cache refresh failed");
            }

            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }
}
