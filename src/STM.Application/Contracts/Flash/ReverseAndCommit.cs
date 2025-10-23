using FluentValidation;

namespace STM.Application.Contracts.Flash;

public sealed record ReserveFlashRequest(string ItemId, int Qty, int TtlSeconds);   
public sealed record CommitFlashRequest(string ReservationId, string OrderId);      

public sealed class ReserveFlashRequestValidator : AbstractValidator<ReserveFlashRequest>
{
    public ReserveFlashRequestValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("ItemId không đúng định dạng GUID");
        RuleFor(x => x.Qty).GreaterThan(0);
        RuleFor(x => x.TtlSeconds).GreaterThan(0);
    }
}

public sealed class CommitFlashRequestValidator : AbstractValidator<CommitFlashRequest>
{
    public CommitFlashRequestValidator()
    {
        RuleFor(x => x.ReservationId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("ReservationId không đúng định dạng GUID");
        RuleFor(x => x.OrderId).NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("OrderId không đúng định dạng GUID");
    }
}
