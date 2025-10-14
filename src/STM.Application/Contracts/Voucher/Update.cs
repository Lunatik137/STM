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
    int? PerUserQuota,
    string Visibility,
    DateTime StartAt,
    DateTime EndAt,
    string? Status,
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
        RuleFor(x => x.PerUserQuota)
        .Must(v => v == null || v >= 1)
        .WithMessage("PerUserQuota phải null (không giới hạn) hoặc >= 1.");
        RuleFor(x => x.StartAt).LessThan(x => x.EndAt);
        RuleFor(x => x.Status)
            .Must(s => s is null or "DRAFT" or "ACTIVE" or "PAUSED" or "EXPIRED")
            .WithMessage("Status không hợp lệ");
        RuleFor(x => x).Custom((r, ctx) =>
        {
            if (string.IsNullOrWhiteSpace(r.Status)) return;
            var now = DateTime.UtcNow;
            var st = r.Status!.ToUpperInvariant();
            if (st == "DRAFT" && !(r.StartAt > now)) ctx.AddFailure("Status", "Status=DRAFT yêu cầu StartAt > hiện tại.");
            if (st == "ACTIVE" && !(r.StartAt <= now && now < r.EndAt)) ctx.AddFailure("Status", "Status=ACTIVE yêu cầu đang trong khoảng hiệu lực.");
            if (st == "EXPIRED" && !(r.EndAt <= now)) ctx.AddFailure("Status", "Status=EXPIRED yêu cầu EndAt đã qua.");
        });
    }
}
