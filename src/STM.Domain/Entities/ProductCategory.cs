namespace STM.Domain.Entities;

public sealed class ProductCategory : AuditableEntity<Guid>
{
    public ProductCategory()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid? ParentId { get; set; } = null;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? Image { get; set; } = null;
    public int? Level { get; set; }
    public bool IsDeleted { get; set; }
}
