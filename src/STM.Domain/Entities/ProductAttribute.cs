namespace STM.Domain.Entities;

public sealed class ProductAttribute
{
    public string Val { get; set; } = null!;
    public Guid? Attribute_Id { get; set; }
    public Guid? Product_Id { get; set; }

    public string Name { get; set; } = null!;
}
