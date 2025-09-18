using Microsoft.EntityFrameworkCore;
using STM.Domain.Entities;

namespace STM.DBMigrations;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Domain.Entities.Attribute> Attributes => Set<Domain.Entities.Attribute>();
    public DbSet<AttributeValue> AttributeValues => Set<AttributeValue>();
    public DbSet<ProductAttribute> ProductAttributes => Set<ProductAttribute>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = "Server=103.163.215.105;Port=3366;Database=stm_dev;Uid=dev;Pwd=123abc@A;";
            optionsBuilder
                .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        base.OnConfiguring(optionsBuilder);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("product");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(120);
            entity.Property(e => e.Description);
            entity.Property(e => e.Price).HasColumnType("bigint");
            entity.Property(e => e.Stock);
            entity.Property(e => e.Sku).HasMaxLength(100);
            entity.Property(e => e.Thumbnail);
            entity.Property(e => e.Status);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("product_category");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Description);
        });

        modelBuilder.Entity<Domain.Entities.Attribute>(entity =>
        {
            entity.ToTable("attribute");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<AttributeValue>(entity =>
        {
            entity.ToTable("attribute_value");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Val).HasMaxLength(50);
        });

        modelBuilder.Entity<ProductAttribute>(entity =>
        {
            entity.ToTable("product_attribute");
            entity.HasKey(e => new { e.ProductId, e.AttributeId });
        });
    }
}
