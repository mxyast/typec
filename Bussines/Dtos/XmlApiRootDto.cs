using System;

namespace Bussines.Dtos;

using System.Xml.Serialization;

[XmlRoot("ProductList")]
public class XmlApiRootDto
{
    [XmlElement("Product")]
    public List<ProductXmlDto> Products { get; set; }
}
