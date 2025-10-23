using FluentValidation;

namespace STM.Application.Contracts.Flash.Item;

public sealed record UpdateFlashItemRequest(
    string Id,
    long? FlashPrice,
    int? StockCommitted,
    int? PerUserLimit,
    int? SortWeight,
    string? Status,
    bool? IsDeleted = null
);

public sealed class UpdateFlashItemRequestValidator : AbstractValidator<UpdateFlashItemRequest>
{
    public UpdateFlashItemRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("Id không đúng định dạng GUID");
        RuleFor(x => x.FlashPrice).Must(v => v is null || v > 0)
            .WithMessage("FlashPrice phải > 0");
        RuleFor(x => x.StockCommitted).Must(v => v is null || v > 0)
            .WithMessage("StockCommitted phải > 0");
        RuleFor(x => x.PerUserLimit).Must(v => v is null || v >= 1)
            .WithMessage("PerUserLimit phải null hoặc >= 1");
        RuleFor(x => x.Status)
            .Must(s => s is null || s!.ToUpper() is "ACTIVE" or "PAUSED" or "ENDED")
            .WithMessage("Status không hợp lệ");
    }
}
