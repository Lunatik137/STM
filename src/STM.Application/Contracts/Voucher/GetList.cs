using FluentValidation;

namespace STM.Application.Contracts.Voucher;

public sealed record GetAllVoucherRequest(
  int PageNumber = 1, int PageSize = 10, string? SearchText = null,
  string? OwnerType = null, string? ShopId = null,
  string? Status = "ALL",
  string? VoucherType = null  
);


public sealed class GetAllVoucherRequestValidator : AbstractValidator<GetAllVoucherRequest>
{
    public GetAllVoucherRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.ShopId)
            .Must(s => string.IsNullOrWhiteSpace(s) || Guid.TryParse(s, out _))
            .WithMessage("ShopId không đúng định dạng GUID");
    }
}

public sealed record VoucherVm(
    Guid Id, string Code, string VoucherType,  
    string Name, string OwnerType, Guid? ShopId,
    string DiscountType, decimal DiscountValue, decimal? MaxDiscount, decimal MinOrderAmount,
    int? TotalQuota, int? PerUserQuota, string Visibility,
    DateTime StartAt, DateTime EndAt, string Status);
