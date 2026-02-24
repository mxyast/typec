using System;

namespace Bussines.Services;


using System.Xml.Linq;
using System.Globalization;

public class TcmbCurrencyService
{
    private readonly HttpClient _httpClient;

    public TcmbCurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetUsdForexSellingAsync()
    {
        var url = "https://www.tcmb.gov.tr/kurlar/today.xml";

        var xmlString = await _httpClient.GetStringAsync(url);

        var document = XDocument.Parse(xmlString);

        var usdNode = document
            .Element("Tarih_Date")
            .Elements("Currency")
            .FirstOrDefault(x => x.Attribute("Kod")?.Value == "USD");

        if (usdNode == null)
            throw new Exception("USD bilgisi bulunamadı.");

        var forexSelling = usdNode.Element("ForexSelling")?.Value;

        if (string.IsNullOrWhiteSpace(forexSelling))
            throw new Exception("ForexSelling değeri boş.");

        return decimal.Parse(forexSelling, CultureInfo.InvariantCulture);
    }
}

