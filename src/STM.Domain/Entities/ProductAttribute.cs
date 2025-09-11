namespace STM.Domain.Entities;

public sealed class ProductAttribute
{
    public Guid ProductId { get; set; }
    public Guid AttributeId { get; set; }
    public string Val { get; set; } = null!;
}
