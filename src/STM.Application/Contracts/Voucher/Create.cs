using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Voucher;

public sealed record CreateVoucherRequest(
    string Code,
    string VoucherType,     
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


public sealed class CreateVoucherRequestValidator : AbstractValidator<CreateVoucherRequest>
{
    private readonly IShopRepository _shopRepo;
    public CreateVoucherRequestValidator(IShopRepository shopRepo)
    {
        _shopRepo = shopRepo;

        RuleFor(x => x.VoucherType).Must(t => t is "SHOP" or "SYSTEM" or "SHIPPING");
        When(x => x.VoucherType == "SHOP", () => {
            RuleFor(x => x.ShopId).NotEmpty().Must(s => Guid.TryParse(s, out _));
        });
        When(x => x.VoucherType != "SHOP", () => {
            RuleFor(x => x.ShopId).Must(s => string.IsNullOrWhiteSpace(s));
        });

        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DiscountType).Must(v => v is "PERCENT" or "AMOUNT");
        RuleFor(x => x.DiscountValue).GreaterThan(0);
        RuleFor(x => x.MinOrderAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PerUserQuota)
        .Must(v => v == null || v >= 1)
        .WithMessage("PerUserQuota phải null (không giới hạn) hoặc >= 1.");
        RuleFor(x => x.StartAt).LessThan(x => x.EndAt);
    }
}
