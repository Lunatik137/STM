namespace STM.Domain.Entities;

public sealed class Brand : AuditableEntity<Guid>
{
    public Brand() {
        Id = Guid.CreateVersion7();
        IsActive = true;
    }

    public string Name { get; set; } = default!;
    public string LogoUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
}
