namespace STM.Application.Contracts.Voucher;

public sealed record GetVoucherDetailRequest(Guid Id);

public sealed record VoucherDetailVm(
    Guid Id, string Code, string VoucherType, string Name, string OwnerType, Guid? ShopId,
    string DiscountType, decimal DiscountValue, decimal? MaxDiscount, decimal MinOrderAmount,
    int? TotalQuota, int? PerUserQuota, string Visibility,
    DateTime StartAt, DateTime EndAt, string Status
);
