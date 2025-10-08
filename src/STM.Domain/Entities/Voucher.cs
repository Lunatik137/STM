namespace STM.Domain.Entities;

public sealed record AppliedVoucher(string VoucherType, Guid? VoucherId, decimal Discount);
public sealed record ApplyManyResult(
    AppliedVoucher Shop, AppliedVoucher System, AppliedVoucher Shipping, decimal TotalDiscount);
public sealed class Voucher : AuditableEntity<Guid>
{
    public Voucher() { Id = Guid.CreateVersion7(); }

    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string VoucherType { get; set; } = "SYSTEM";
    public string OwnerType { get; set; } = "PLATFORM"; 
    public Guid? ShopId { get; set; }

    public string DiscountType { get; set; } = "PERCENT"; 
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public decimal MinOrderAmount { get; set; }

    public int? TotalQuota { get; set; }
    public int PerUserQuota { get; set; } = 1;

    public string Visibility { get; set; } = "PUBLIC"; 
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string Status { get; set; } = "ACTIVE";   

    public bool IsDeleted { get; set; } = false;
}
