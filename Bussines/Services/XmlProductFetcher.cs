using System;

namespace Bussines.Services;

using System.Xml.Serialization;
using Bussines.Dtos;
public class XmlProductFetcher
{
    private readonly HttpClient _http;

    public XmlProductFetcher(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ProductXmlDto>> FetchAsync(string url)
    {
        var xml = await _http.GetStringAsync(url);
    

        var serializer = new XmlSerializer(typeof(XmlApiRootDto));
        using var reader = new StringReader(xml);

        var result = (XmlApiRootDto)serializer.Deserialize(reader);
        return result.Products;
    }
}
