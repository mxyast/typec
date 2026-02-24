namespace Bussines.Dtos;

using System.Xml.Serialization;
public class PricingDto
{
    [XmlElement("Price")]
    public decimal Price { get; set; }

    [XmlElement("Currency")]
    public string ? Currency { get; set; }

    [XmlElement("CurrencySymbol")]
    public string ? CurrencySymbol { get; set; }

    [XmlElement("VAT")]
    public decimal Vat { get; set; }

    [XmlElement("Discount")]
    public decimal Discount { get; set; }
}
