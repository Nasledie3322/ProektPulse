using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Models;

namespace PulseInventoryApi.Infrastructure.Background;

public class LowStockMonitorHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LowStockMonitorHostedService> _logger;

    public LowStockMonitorHostedService(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<LowStockMonitorHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckLowStockAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Low stock monitor failed");
            }

            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }

    private async Task CheckLowStockAsync(CancellationToken cancellationToken)
    {
        var threshold = _configuration.GetValue<int?>("StockMonitor:Threshold") ?? 5;
        var dedupeMinutes = _configuration.GetValue<int?>("StockMonitor:DedupeMinutes") ?? 60;
        var now = DateTime.UtcNow;
        var since = now.AddMinutes(-dedupeMinutes);

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var lowStock = await context.Products
            .AsNoTracking()
            .Where(p => p.StockQuantity <= threshold)
            .Select(p => new { p.Id, p.Name, p.StockQuantity })
            .ToListAsync(cancellationToken);

        if (lowStock.Count == 0)
            return;

        foreach (var product in lowStock)
        {
            var message = $"Low stock: {product.Name} (qty={product.StockQuantity})";

            foreach (var role in new[] { Roles.Admin, Roles.Manager })
            {
                var exists = await context.Notifications.AnyAsync(n =>
                        n.ProductId == product.Id &&
                        n.AudienceRole == role &&
                        n.Type == "LowStock" &&
                        n.CreatedAtUtc >= since,
                    cancellationToken);

                if (exists)
                    continue;

                context.Notifications.Add(new Notification
                {
                    CreatedAtUtc = now,
                    AudienceRole = role,
                    Type = "LowStock",
                    Message = message,
                    ProductId = product.Id,
                    IsRead = false
                });
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Low stock monitor: created notifications for {Count} products", lowStock.Count);
    }
}
