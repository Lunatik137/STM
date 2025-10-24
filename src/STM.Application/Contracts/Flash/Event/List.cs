using FluentValidation;

namespace STM.Application.Contracts.Flash.Event;

public sealed record GetByDateSlotWithItemsRequest(
    DateOnly? EventDate,       
    int? SlotId,               
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    string? OwnerType = null, 
    string? ShopId = null, 
    string Status = "ALL" 
);
public sealed class GetByDateSlotWithItemsValidator : AbstractValidator<GetByDateSlotWithItemsRequest>
{
    public GetByDateSlotWithItemsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1);
        RuleFor(x => x.SlotId)
            .Must(s => s is null || (s >= 1 && s <= 8))
            .WithMessage("SlotId phải nằm trong 1..8");
        RuleFor(x => x.OwnerType)
            .Must(s => string.IsNullOrWhiteSpace(s) || s is "PLATFORM" or "SHOP");
        RuleFor(x => x.ShopId)
            .Must(s => string.IsNullOrWhiteSpace(s) || Guid.TryParse(s, out _))
            .WithMessage("ShopId không đúng định dạng GUID");
        RuleFor(x => x.Status)
            .Must(s => s!.ToUpper() is "ALL" or "DRAFT" or "ACTIVE" or "PAUSED" or "ENDED");
    }
}
