using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities.Concreate;
using System.Xml.Serialization;
using System.Text;
using Bussines.Dtos.Response;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // GET: ProductsController
        private readonly EcommerceDbContext _context;

        public ProductsController(EcommerceDbContext context)
        {
            _context = context;
        }


       [HttpGet("xml")]
public async Task<IActionResult> GetXml()
{
    var usdRate = await _context.CurrencyRates
        .Where(x => x.CurrencyCode == "USD")
        .OrderByDescending(x => x.RateDate)
        .Select(x => x.ForexSelling)
        .FirstOrDefaultAsync();

    if (usdRate == 0)
        return BadRequest("USD kuru bulunamadı.");

    var products = await _context.Products
        .Include(x => x.Price)
        .Include(x => x.Category)
        .Include(x => x.Brand)
        .Include(x => x.ProductImages)
        .Where(x => x.Price != null && x.Price.SalePrice > 0) // 0 fiyatlı ürünleri gönderme
        .ToListAsync();

    var response = new ProductListXmlResponse
    {
        Products = products.Select(p =>
        {
            var usdPrice = p.Price?.SalePrice ?? 0;

            var tlPrice = usdPrice * usdRate;
            var priceWithProfit = tlPrice * 1.15m; // %15 kar
            var finalPrice = Math.Ceiling(priceWithProfit); // Üst basamağa yuvarla

            return new ProductXmlResponse
            {
                Id = p.XmlProductId,
                Barcode = p.Barcode,
                StockCode = p.StockCode,
                Brand = p.Brand?.Name,
                Category = p.Category?.Name,
                Stock = p.Stock,
                Name = p.Name,
                Slug = p.Slug,
                Description = p.Description,
                UpdatedAt = DateTime.UtcNow,
                Pricing = new PricingXmlResponse
                {
                    Price = finalPrice,
                    VAT = p.Price?.Vat ?? 0,
                    Discount = p.Price?.Discount ?? 0,
                    Currency = "TRY"
                },
                Images = new ImagesXmlResponse
                {
                    Image = p.ProductImages.Select(i => i.Path).ToList()
                }
            };
        }).ToList()
    };

    var serializer = new XmlSerializer(typeof(ProductListXmlResponse));

    using var stringWriter = new StringWriter();
    serializer.Serialize(stringWriter, response);

    return Content(stringWriter.ToString(), "application/xml", Encoding.UTF8);
}

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }
    }
}
