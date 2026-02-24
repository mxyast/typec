using System;

namespace Bussines.Background;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Bussines.Services;
public class DailyCurrencyBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DailyCurrencyBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRun = DateTime.Today.AddHours(16);

            if (now > nextRun)
                nextRun = nextRun.AddDays(1);

            var delay = nextRun - now;

            await Task.Delay(delay, stoppingToken);

            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<TcmbService>();

            await service.SaveUsdRateAsync(DateTime.Today);

        }
    }
}
