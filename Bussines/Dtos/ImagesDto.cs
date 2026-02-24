using System;

namespace Bussines.Dtos;

using System.Xml.Serialization;

public class ImagesDto
{
    [XmlElement("Image")]
    public List<string> ? ImageUrls { get; set; }
}