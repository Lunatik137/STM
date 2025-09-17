namespace STM.Application.Contracts.Attribute;
public record AttributeVm(
    Guid Id,
    Guid? ProductCategoryId,
    string Name,
    string Description,
    DateTime CreatedAt,
    string? CreatedBy
);
public record AttributeDetailVm(
    Guid Id,
    Guid? ProductCategoryId,
    string Name,
    string Description
);
