using System;
using System.Xml.Serialization;
namespace Bussines.Dtos.Response;

public class PricingXmlResponse
{
    [XmlElement("Price")]
    public decimal Price { get; set; }

    [XmlElement("Currency")]
    public string Currency { get; set; }

    [XmlElement("VAT")]
    public decimal VAT { get; set; }

    [XmlElement("Discount")]
    public decimal Discount { get; set; }
}
