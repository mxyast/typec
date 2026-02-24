using System;
using Microsoft.EntityFrameworkCore;
using DataAccess.Contexts;
using Entities.Concreate;
using System.Xml.Linq;
using System.Globalization;
using Microsoft.Extensions.Logging;

using System.Linq;


namespace Bussines.Services;

public class TcmbService
{
    private readonly HttpClient _httpClient;
    private readonly EcommerceDbContext _context;
    private readonly ILogger<TcmbService> _logger;

    public TcmbService(
        HttpClient httpClient,
        EcommerceDbContext context,
        ILogger<TcmbService> logger)
    {
        _httpClient = httpClient;
        _context = context;
        _logger = logger;
    }

    public async Task<bool> SaveUsdRateAsync(DateTime date)
    {
        try
        {
            date = date.Date;

            // Aynı gün varsa tekrar ekleme
            bool exists = await _context.CurrencyRates
                .AnyAsync(x => x.CurrencyCode == "USD" && x.RateDate == date);

            if (exists)
            {
                _logger.LogInformation("USD kuru zaten mevcut: {Date}", date);
                return false;
            }

            var url = BuildTcmbUrl(date);

            var xmlString = await _httpClient.GetStringAsync(url);

            var document = XDocument.Parse(xmlString);

            var usdNode = document
                .Element("Tarih_Date")?
                .Elements("Currency")
                .FirstOrDefault(x => x.Attribute("Kod")?.Value == "USD");

            if (usdNode == null)
            {
                _logger.LogWarning("USD node bulunamadı: {Date}", date);
                return false;
            }

            var rate = new CurrencyRate
            {
                CurrencyCode = "USD",
                RateDate = date,
                ForexBuying = ParseDecimal(usdNode.Element("ForexBuying")?.Value),
                ForexSelling = ParseDecimal(usdNode.Element("ForexSelling")?.Value),
                BanknoteBuying = ParseDecimal(usdNode.Element("BanknoteBuying")?.Value),
                BanknoteSelling = ParseDecimal(usdNode.Element("BanknoteSelling")?.Value)
            };

            _context.CurrencyRates.Add(rate);
            await _context.SaveChangesAsync();

            _logger.LogInformation("USD kuru kaydedildi: {Date}", date);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TCMB kur çekme hatası: {Date}", date);
            return false;
        }
    }

    private static string BuildTcmbUrl(DateTime date)
    {
        if (date == DateTime.Today)
            return "https://www.tcmb.gov.tr/kurlar/today.xml";

        string yearMonth = date.ToString("yyyyMM");
        string dayMonthYear = date.ToString("ddMMyyyy");

        return $"https://www.tcmb.gov.tr/kurlar/{yearMonth}/{dayMonthYear}.xml";
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        return decimal.Parse(value, CultureInfo.InvariantCulture);
    }
}
