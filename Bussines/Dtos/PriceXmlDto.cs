using System;

namespace Bussines.Dtos;

using System.Xml.Serialization;

public class PriceXmlDto
{
    [XmlElement("sale_price")]
    public decimal SalePrice { get; set; }

    [XmlElement("vat")]
    public decimal Vat { get; set; }

    [XmlElement("discount")]
    public decimal Discount { get; set; }

    [XmlElement("currency")]
    public string ? Currency { get; set; }

    [XmlElement("currency_symbol")]
    public string ? CurrencySymbol { get; set; }
}
