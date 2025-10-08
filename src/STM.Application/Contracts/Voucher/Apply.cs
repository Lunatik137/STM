
namespace STM.Application.Contracts.Voucher;
public sealed record ApplyManyReq(
    Guid? ShopId,
    decimal OrderAmount,
    decimal ItemsEligible,
    decimal ShippingEligible,
    string? ShopCode,
    string? SystemCode,
    string? ShippingCode);
