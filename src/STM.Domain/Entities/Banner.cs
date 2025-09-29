namespace STM.Domain.Entities;

public sealed class Banner : AuditableEntity<Guid>
{
    public Banner()
    {
        Id = Guid.CreateVersion7();
        IsActive = true;
    }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? LinkUrl { get; set; }
    public string ImageUrl { get; set; } = null!;
    public int Priority { get; set; } = 0;

    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
}
