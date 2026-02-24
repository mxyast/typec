using System;
using Entities.Concreate;
using System.Xml.Serialization;

namespace Bussines.Dtos.Response;

using System.Xml.Serialization;

[XmlRoot("ProductList")]
public class ProductListXmlResponse
{
    [XmlElement("Product")]
    public List<ProductXmlResponse> Products { get; set; }
}

