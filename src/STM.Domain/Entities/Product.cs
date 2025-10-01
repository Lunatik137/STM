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
    public Guid? Shop_Id { get; set; }
    public string Thumbnail { get; set; } = null!;
    public ProductStatus Status { get; set; } = ProductStatus.Active;
    public Guid? Category_Id { get; set; }
    public bool IsDeleted { get; set; }

    public string Created_By { get; set; }
    public string Last_Updated_By { get; set; }
    public string? Violation_note { get; set; }

    public string? Violation_type { get; set; }

  
    public string? Content_quality { get; set; }
    public string? Wrong_info { get; set; }
    public string? Image_issue { get; set; }
    public string? Missing_info { get; set; }
    public string? Other_issue { get; set; }

    public int SalesCount { get; set; }
    public int Stock_remain { get; set; }
}

public enum ProductStatus
{
    Active = 1,
    Inactive = 2,
    Pending = 3,
    Draft = 4,
    Violation = 5,
    Hidden = 6
}
