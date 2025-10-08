namespace STM.Application.Contracts.Brand;

public sealed record GetBrandDetailRequest(Guid Id);

public sealed record BrandDetailVm(
    Guid Id,
    string Name,
    string LogoUrl,
    string? Description,
    DateTime CreatedAt,
    bool IsActive,
    string? CreatedBy,
    DateTime? LastUpdatedAt,
    string? LastUpdatedBy
);
