using System;

namespace Entities.Concreate;

public class Price
{
    public Guid Id { get; set; }
    public decimal SalePrice { get; set; }
    public decimal Vat { get; set; }
    public decimal Discount { get; set; }
    public string ? Currency { get; set; }
    public string ? CurrencySymbol { get; set; }

    public Guid ProductId { get; set; }
    public Product ? Product { get; set; }
}
