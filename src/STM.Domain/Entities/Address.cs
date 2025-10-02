namespace STM.Domain.Entities;

public sealed class Address : Entity<Guid>
{
    public Address()
    {
        Id = Guid.NewGuid();
    }
    public Guid UserId { get; set; }
    public string ShippingName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string AddressText { get; set; } = null!;
    public string? Ward { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string Country { get; set; } = "Vietnam";
    public int Status { get; set; }    
    public int Type { get; set; }      
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
