using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.AttributeValue;
public sealed record GetAllAttributeValueRequest(
        int PageNumber = 1,
        int PageSize = 10,
        string? SearchText = null,
        string? AttributeId = null
    );

public sealed class GetAllAttributeValueRequestValidator : AbstractValidator<GetAllAttributeValueRequest>
{
    public GetAllAttributeValueRequestValidator()
    {
        RuleFor(x => x.AttributeId)
            .Must(s => string.IsNullOrWhiteSpace(s) || Guid.TryParse(s, out _))
            .WithMessage("AttributeId không đúng định dạng GUID");
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
    }
}

public sealed record AttributeValueVm(
    Guid Id,
    Guid? AttributeId,
    string Val
);
