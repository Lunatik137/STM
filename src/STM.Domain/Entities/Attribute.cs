namespace STM.Domain.Entities;

public sealed class Attribute : AuditableEntity<Guid>
{
    public Attribute()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid? ProductCategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsDeleted { get; set; }
}
