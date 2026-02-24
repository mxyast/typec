using System;
using Entities.Concreate;
using System.Xml.Serialization;

namespace Bussines.Dtos.Response;

public class ProductXmlResponse
{
    [XmlElement("ID")]
    public int Id { get; set; }

    [XmlElement("Barcode")]
    public string Barcode { get; set; }

    [XmlElement("StockCode")]
    public string StockCode { get; set; }

    [XmlElement("Brand")]
    public string Brand { get; set; }

    [XmlElement("Category")]
    public string Category { get; set; }

    [XmlElement("Stock")]
    public int Stock { get; set; }

    [XmlElement("Name")]
    public string Name { get; set; }

    [XmlElement("Slug")]
    public string Slug { get; set; }

    [XmlElement("Description")]
    public string Description { get; set; }

    [XmlElement("Pricing")]
    public PricingXmlResponse Pricing { get; set; }

    [XmlElement("Images")]
    public ImagesXmlResponse Images { get; set; }

    [XmlElement("UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
}
