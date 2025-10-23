using FluentValidation;

namespace STM.Application.Contracts.Flash.Item;

public sealed record AddFlashItemRequest(
    string EventId,
    string ProductId,
    string ShopId,         
    long FlashPrice,
    int StockCommitted,
    int? PerUserLimit,
    int? SortWeight
);

public sealed class AddFlashItemRequestValidator : AbstractValidator<AddFlashItemRequest>
{
    public AddFlashItemRequestValidator()
    {
        RuleFor(x => x.EventId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("EventId không đúng định dạng GUID");
        RuleFor(x => x.ProductId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("ProductId không đúng định dạng GUID");
        RuleFor(x => x.ShopId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("ShopId không đúng định dạng GUID");
        RuleFor(x => x.FlashPrice).GreaterThan(0);
        RuleFor(x => x.StockCommitted).GreaterThan(0);
        RuleFor(x => x.PerUserLimit).Must(v => v is null || v >= 1)
            .WithMessage("PerUserLimit phải null hoặc >= 1");
    }
}
