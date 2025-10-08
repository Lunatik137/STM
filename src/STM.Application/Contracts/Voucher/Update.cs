using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Voucher;

public sealed record UpdateVoucherRequest(
    string Id,
    string Code,
    string VoucherType,   
    string Name,
    string? ShopId,
    string DiscountType,
    decimal DiscountValue,
    decimal? MaxDiscount,
    decimal MinOrderAmount,
    int? TotalQuota,
    int PerUserQuota,
    string Visibility,
    DateTime StartAt,
    DateTime EndAt,
    bool IsDeleted
);


public sealed class UpdateVoucherRequestValidator : AbstractValidator<UpdateVoucherRequest>
{
    private readonly IVoucherRepository _repo;

    public UpdateVoucherRequestValidator(IVoucherRepository repo)
    {
        _repo = repo;

        RuleFor(x => x.Id)
            .NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("Id không đúng định dạng GUID")
            .MustAsync(async (s, ct) =>
            {
                Guid.TryParse(s, out var id);
                var exists = await _repo.ExistsAsync(id);
                return !exists.IsError && exists.Value;
            })
            .WithMessage("Id không tồn tại");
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
        RuleFor(x => x.PerUserQuota).GreaterThanOrEqualTo(1);
        RuleFor(x => x.StartAt).LessThan(x => x.EndAt);
    }
}
