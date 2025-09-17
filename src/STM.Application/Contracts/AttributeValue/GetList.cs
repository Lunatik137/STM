namespace STM.Application.Contracts.AttributeValue;
public sealed record GetAllAttributeValueRequest(
        int PageNumber = 1,
        int PageSize = 10,
        string? SearchText = null,
        Guid? AttributeId = null
    );

public sealed record AttributeValueVm(
    Guid Id,
    Guid? AttributeId,
    string Val
);
