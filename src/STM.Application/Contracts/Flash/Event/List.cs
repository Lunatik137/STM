using FluentValidation;

namespace STM.Application.Contracts.Flash.Event;

public sealed record GetFlashEventsRequest(
    int PageNumber = 1, int PageSize = 10,
    string? OwnerType = null,    
    string? ShopId = null,       
    string? Status = "ALL",      
    string? SearchText = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
);

public sealed class GetFlashEventsRequestValidator : AbstractValidator<GetFlashEventsRequest>
{
    public GetFlashEventsRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1);
        RuleFor(x => x.OwnerType)
            .Must(s => string.IsNullOrWhiteSpace(s) || s is "PLATFORM" or "SHOP")
            .WithMessage("OwnerType phải là PLATFORM hoặc SHOP");
        RuleFor(x => x.ShopId)
            .Must(s => string.IsNullOrWhiteSpace(s) || Guid.TryParse(s, out _))
            .WithMessage("ShopId không đúng định dạng GUID");
        RuleFor(x => x.Status)
            .Must(s => string.IsNullOrWhiteSpace(s) || s!.ToUpper() is "ALL" or "DRAFT" or "ACTIVE" or "PAUSED" or "ENDED")
            .WithMessage("Status không hợp lệ");
        RuleFor(x => x)
            .Must(r => r.FromDate is null || r.ToDate is null || r.FromDate <= r.ToDate)
            .WithMessage("FromDate phải <= ToDate");
    }
}
