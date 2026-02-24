using System;
using System.Xml.Serialization;
namespace Bussines.Dtos.Response;

public class ImagesXmlResponse
{
    [XmlElement("Image")]
    public List<string> Image { get; set; }
}
