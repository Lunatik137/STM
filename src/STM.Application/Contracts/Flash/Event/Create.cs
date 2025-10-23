using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Flash.Event;

public sealed record AdminCreateFlashEventRequest(
    string Name,
    DateOnly EventDate,
    int SlotId,         
    int? MaxItems
);

public sealed record ShopCreateFlashEventRequest(
    string Name,
    string ShopId,        
    DateOnly EventDate,
    int SlotId,          
    int? MaxItems
);

public sealed class AdminCreateFlashEventRequestValidator : AbstractValidator<AdminCreateFlashEventRequest>
{
    private readonly IFlashRepository _repo;
    public AdminCreateFlashEventRequestValidator(IFlashRepository repo)
    {
        _repo = repo;

        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.SlotId).InclusiveBetween(1, 8);
        RuleFor(x => x.MaxItems).Must(v => v is null || v >= 1)
            .WithMessage("MaxItems phải null hoặc >= 1");

    }
}

public sealed class ShopCreateFlashEventRequestValidator : AbstractValidator<ShopCreateFlashEventRequest>
{
    public ShopCreateFlashEventRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ShopId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("ShopId không đúng định dạng GUID");
        RuleFor(x => x.SlotId).InclusiveBetween(1, 8);
        RuleFor(x => x.MaxItems).Must(v => v is null || v >= 1)
            .WithMessage("MaxItems phải null hoặc >= 1");
    }
}
