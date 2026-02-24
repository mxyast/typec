using System;

namespace Bussines.Services;

public class CurrencyService
{
    private decimal? _usdRate;
    private DateTime _lastFetch;

    public async Task<decimal> GetUsdRateAsync()
    {
        if (_usdRate.HasValue &&
            DateTime.UtcNow - _lastFetch < TimeSpan.FromHours(1))
            return _usdRate.Value;

        _usdRate = await FetchUsdRateAsync();
        _lastFetch = DateTime.UtcNow;

        return _usdRate.Value;
    }

    private async Task<decimal> FetchUsdRateAsync()
    {
        // API / TCMB / sabit servis
        return 32.45m; // örnek
    }
}