using Microsoft.AspNetCore.Http;

namespace STM.Application.Contracts.Brand;

public sealed record UpdateBrandRequest(
    Guid Id,
    string Name,
    string? Description,
    bool? IsActive
);
public sealed class UpdateBrandForm
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    public IFormFile? Logo { get; set; }
}
