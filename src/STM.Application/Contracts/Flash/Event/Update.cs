using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Flash.Event;

public sealed record UpdateFlashEventRequest(
    string Id,                 
    string? Name,
    DateOnly? EventDate,
    int SlotId,            
    int? MaxItems,
    string? Status             
);

public sealed class UpdateFlashEventRequestValidator : AbstractValidator<UpdateFlashEventRequest>
{
    private readonly IFlashRepository _repo;
    public UpdateFlashEventRequestValidator(IFlashRepository repo)
    {
        _repo = repo;

        RuleFor(x => x.Id).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("Id không đúng định dạng GUID");

        RuleFor(x => x.SlotId).InclusiveBetween(1, 8);

        RuleFor(x => x.MaxItems).Must(v => v is null || v >= 1)
            .WithMessage("MaxItems phải null hoặc >= 1");

        RuleFor(x => x.Status)
            .Must(s => s is null || s!.ToUpper() is "DRAFT" or "ACTIVE" or "PAUSED" or "ENDED")
            .WithMessage("Status không hợp lệ");
    }
}
