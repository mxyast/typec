using System;

namespace Entities.Concreate;

public class CurrencyRate
{
    public Guid Id { get; set; }

    public string CurrencyCode { get; set; } = null!; // USD

    public DateTime RateDate { get; set; }

    public decimal ForexBuying { get; set; }
    public decimal ForexSelling { get; set; }

    public decimal BanknoteBuying { get; set; }
    public decimal BanknoteSelling { get; set; }
}