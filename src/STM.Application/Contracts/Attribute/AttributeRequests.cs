namespace STM.Application.Contracts.Attribute;
public record GetAllAttributeRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    Guid? ProductCategoryId = null
);
public record GetAttributeDetailRequest(Guid Id);
public record CreateAttributeRequest(
    Guid? ProductCategoryId,
    string Name,
    string Description
);
public record UpdateAttributeRequest(
    Guid Id,
    Guid? ProductCategoryId,
    string Name,
    string Description
);


