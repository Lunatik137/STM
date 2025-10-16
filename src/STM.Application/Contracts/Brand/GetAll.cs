namespace STM.Application.Contracts.Brand;

public sealed record GetAllBrandRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    bool? IsActive = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
);

public sealed record BrandVm(
    Guid Id,
    string Name,
    string LogoUrl,
    DateTime CreatedAt,
    bool IsActive
);
