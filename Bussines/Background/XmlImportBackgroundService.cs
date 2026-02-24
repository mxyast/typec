using System;

namespace Bussines.Background;

using Microsoft.Extensions.Hosting;
using Bussines.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class XmlImportBackgroundService : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<XmlImportBackgroundService> _logger;
    private const string XmlUrl = "https://api.romm.tr/api/xml/products?size=9550";

    public XmlImportBackgroundService(IServiceProvider sp, ILogger<XmlImportBackgroundService> logger)
    {
        _sp = sp;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var fetcher = scope.ServiceProvider.GetRequiredService<XmlProductFetcher>();
                var importer = scope.ServiceProvider.GetRequiredService<ProductImportService>();

                var products = await fetcher.FetchAsync(XmlUrl);
                await importer.ImportAsync(products);

                _logger.LogInformation("XML import başarılı: {Count} ürün", products.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "XML import sırasında hata oluştu");
            }

            await Task.Delay(TimeSpan.FromHours(3), stoppingToken);
        }
    }
}
