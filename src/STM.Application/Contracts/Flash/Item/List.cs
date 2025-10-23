using FluentValidation;

namespace STM.Application.Contracts.Flash.Item;

public sealed record ListItemsBySlotRequest(
    DateOnly EventDate,
    int SlotId       
);

public sealed class ListItemsBySlotRequestValidator : AbstractValidator<ListItemsBySlotRequest>
{
    public ListItemsBySlotRequestValidator()
    {
        RuleFor(x => x.SlotId).InclusiveBetween(1, 8);
    }
}
