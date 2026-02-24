using System;

namespace Bussines.Services;

using Microsoft.EntityFrameworkCore;
using DataAccess.Contexts;
using Bussines.Dtos;
using Entities.Concreate;

public class ProductImportService
{
    private readonly EcommerceDbContext _db;

    public ProductImportService(EcommerceDbContext db)
    {
        _db = db;
    }

    public async Task ImportAsync(List<ProductXmlDto> dtos)
    {
        // 🔥 1) Başta tüm kategori ve markaları memory'e al
        var existingCategories = await _db.Categories.ToListAsync();
        var existingBrands = await _db.Brands.ToListAsync();

        foreach (var dto in dtos)
        {
            var categorySlug = GenerateSlug(dto.Category);
            var brandSlug = GenerateSlug(dto.Brand);

            var product = await _db.Products
                .Include(x => x.Price)
                .Include(x => x.ProductImages)
                .FirstOrDefaultAsync(x => x.XmlProductId == dto.XmlProductId);

            // ✅ CATEGORY (DB yerine memory kontrol)
            var category = existingCategories
                .FirstOrDefault(x => x.Slug == categorySlug);

            if (category == null)
            {
                category = new Category
                {
                    Name = dto.Category,
                    Slug = categorySlug
                };

                _db.Categories.Add(category);
                existingCategories.Add(category); // 🔥 kritik satır
            }

            // ✅ BRAND (DB yerine memory kontrol)
            var brand = existingBrands
                .FirstOrDefault(x => x.Slug == brandSlug);

            if (brand == null)
            {
                brand = new Brand
                {
                    Name = dto.Brand,
                    Slug = brandSlug
                };

                _db.Brands.Add(brand);
                existingBrands.Add(brand); // 🔥 kritik satır
            }

            // ✅ PRODUCT UPSERT
            if (product == null)
            {
                product = new Product
                {
                    XmlProductId = dto.XmlProductId,
                    Barcode = dto.Barcode,
                    Slug = dto.Slug,
                    StockCode = dto.StockCode,
                    Name = dto.Name,
                    Stock = dto.Stock,
                    Description = dto.Description,
                    Category = category,
                    Brand = brand,
                    Price = new Price(),
                    ProductImages = new List<ProductImage>()
                };

                _db.Products.Add(product);
            }
            else
            {
                product.Stock = dto.Stock;
                product.Name = dto.Name;
                product.Description = dto.Description;
                product.Barcode = dto.Barcode;
                product.Slug = dto.Slug;
                product.StockCode = dto.StockCode;
                product.Category = category;
                product.Brand = brand;
            }

            // ✅ PRICE UPDATE
            product.Price.SalePrice = dto.Pricing?.Price ?? 0;
            product.Price.Vat = dto.Pricing?.Vat ?? 0;
            product.Price.Discount = dto.Pricing?.Discount ?? 0;
            product.Price.Currency = dto.Pricing?.Currency;
            product.Price.CurrencySymbol = dto.Pricing?.CurrencySymbol;

            // ✅ IMAGES
            if (dto.Images?.ImageUrls != null)
            {
                product.ProductImages?.Clear();

                foreach (var url in dto.Images.ImageUrls)
                {
                    product.ProductImages.Add(new ProductImage
                    {
                        Path = url
                    });
                }
            }
        }

        await _db.SaveChangesAsync();
    }
    private string GenerateSlug(string text)
    {
        return text?
            .ToLower()
            .Replace(" ", "-")
            .Replace("ı", "i")
            .Replace("ğ", "g")
            .Replace("ü", "u")
            .Replace("ş", "s")
            .Replace("ö", "o")
            .Replace("ç", "c");
    }
}
