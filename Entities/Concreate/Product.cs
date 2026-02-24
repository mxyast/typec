using System;
using System.Xml;

namespace Entities.Concreate;

public class Product
{
    public Guid Id { get; set; }
    public int XmlProductId { get; set; } // XML product_id
    public string ? Barcode { get; set; }
    public string ? Slug { get; set; }
    public string ? StockCode { get; set; }
    public string ? Name { get; set; }
    public int Stock { get; set; }
    public string ? Description { get; set; }

    public Guid CategoryId { get; set; }
    public Category ?Category { get; set; }

    public Guid BrandId { get; set; }
    public Brand ?Brand { get; set; }

    public Price ?Price { get; set; }
    public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

}
