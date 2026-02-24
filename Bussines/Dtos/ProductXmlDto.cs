using System;

namespace Bussines.Dtos;

using System.Xml.Serialization;

public class ProductXmlDto
{
    [XmlElement("ID")]
    public int XmlProductId { get; set; }

      [XmlElement("Barcode")]
    public string ? Barcode { get; set; }

    [XmlElement("StockCode")]
    public string ? StockCode { get; set; }

    [XmlElement("Brand")]
    public string ? Brand { get; set; }

    [XmlElement("Category")]
    public string ? Category { get; set; }

    [XmlElement("Stock")]
    public int Stock { get; set; }

    [XmlElement("Name")]
    public string ? Name { get; set; }

    [XmlElement("Slug")]
    public string ? Slug { get; set; }

    [XmlElement("Description")]
    public string ? Description { get; set; }

    [XmlElement("Pricing")]
    public PricingDto ? Pricing { get; set; }

    [XmlElement("Images")]
    public ImagesDto ? Images { get; set; }

    [XmlElement("UpdatedAt")]
    public string ? UpdatedAt { get; set; }
}
