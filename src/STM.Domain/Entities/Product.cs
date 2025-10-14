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
    public string? Recomment { get; set; }

    public Double  Rating { get; set; }

    public int  Number_comment { get; set; }
    public DateTime? Violation_time { get; set; } = null;
    public int NumberLike { get; set; } = 0;
    public bool IsFavorite { get; set; } = false;

    public int NumberView { get; set; } = 0;

    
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

public enum ContentQualityType
{
    Needs_improvement = 1,
    Meets_standards = 2
}
public enum IssueType
{
    Incorrect_product_information = 1,
    Images = 2,
    Missing_important_information = 3,
    Other_information = 4
}

public enum IsDeleted
{
    IsDeleted = 1
}


