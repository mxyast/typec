
using Entities.Concreate;
using Microsoft.EntityFrameworkCore;
namespace DataAccess.Contexts;

public class EcommerceDbContext : DbContext
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options)
           : base(options)
    {
    }


    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<CurrencyRate> CurrencyRates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasIndex(x => x.XmlProductId)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Price)
            .WithOne(p => p.Product)
            .HasForeignKey<Price>(p => p.ProductId);

        modelBuilder.Entity<Category>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        modelBuilder.Entity<Brand>()
            .HasIndex(x => x.Slug)
            .IsUnique();


        base.OnModelCreating(modelBuilder);
    }
}
