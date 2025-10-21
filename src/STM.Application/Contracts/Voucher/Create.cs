using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Voucher;

public sealed record AdminCreateVoucherRequest(
    string Code,
    string VoucherType,     
    string Name,
    string DiscountType,
    decimal DiscountValue,
    decimal? MaxDiscount,
    decimal MinOrderAmount,
    int? TotalQuota,
    int? PerUserQuota,
    string Visibility,
    DateTime StartAt,
    DateTime EndAt
);

public sealed record ShopCreateVoucherRequest(
    string Code,
    string Name,
    string? ShopId,
    string DiscountType,
    decimal DiscountValue,
    decimal? MaxDiscount,
    decimal MinOrderAmount,
    int? TotalQuota,
    int? PerUserQuota,
    string Visibility,
    DateTime StartAt,
    DateTime EndAt
);


public sealed class AdminCreateVoucherRequestValidator : AbstractValidator<AdminCreateVoucherRequest>
{
    public AdminCreateVoucherRequestValidator()
    {

        RuleFor(x => x.VoucherType).Must(t => t is "SYSTEM" or "SHIPPING").WithMessage("VoucherType phải là SYSTEM hoặc SHIPING");

        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DiscountType).Must(v => v is "PERCENT" or "AMOUNT").WithMessage("DiscountType phải là PERCENT hoặc AMOUNT");
        RuleFor(x => x.DiscountValue).GreaterThan(0);
        RuleFor(x => x.MinOrderAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PerUserQuota)
        .Must(v => v == null || v >= 1)
        .WithMessage("PerUserQuota phải null (không giới hạn) hoặc >= 1.");
        RuleFor(x => x.StartAt).LessThan(x => x.EndAt);
    }
}

public sealed class ShopCreateVoucherRequestValidator : AbstractValidator<ShopCreateVoucherRequest>
{
    public ShopCreateVoucherRequestValidator()
    {
        RuleFor(x => x.ShopId).NotEmpty().Must(s => Guid.TryParse(s, out _));

        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DiscountType).Must(v => v is "PERCENT" or "AMOUNT").WithMessage("DiscountType phải là PERCENT hoặc AMOUNT");
        RuleFor(x => x.DiscountValue).GreaterThan(0);
        RuleFor(x => x.MinOrderAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PerUserQuota)
        .Must(v => v == null || v >= 1)
        .WithMessage("PerUserQuota phải null (không giới hạn) hoặc >= 1.");
        RuleFor(x => x.StartAt).LessThan(x => x.EndAt);
    }
}
