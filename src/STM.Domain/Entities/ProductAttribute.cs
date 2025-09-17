namespace STM.Domain.Entities;

public sealed class ProductAttribute
{
    public Guid ProductId { get; set; }
    public Guid AttributeId { get; set; }
    public string Val { get; set; } = null!;
    public Guid? Attribute_Id { get; set; }
    public Guid? Product_Id { get; set; }
}
