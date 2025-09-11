namespace STM.Domain.Entities;

public sealed class Product : AuditableEntity<Guid>
{
    public Product()
    {
        Id = Guid.NewGuid();
    }

    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public long? Price { get; set; }
    public int? Stock { get; set; }
    public string Sku { get; set; } = null!;
    public Guid? CategoryId { get; set; }
    public string Thumbnail { get; set; } = null!;
    public ProductStatus Status { get; set; } = ProductStatus.Active;
}

public enum ProductStatus
{
    Active = 1,
    Inactive = 2,
}
