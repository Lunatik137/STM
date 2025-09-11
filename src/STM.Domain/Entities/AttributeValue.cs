namespace STM.Domain.Entities;

public sealed class AttributeValue : Entity<Guid>
{
    public AttributeValue()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid? AttributeId { get; set; }
    public string Val { get; set; } = null!;
}
