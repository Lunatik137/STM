using Microsoft.AspNetCore.Http;

namespace STM.Application.Contracts.Brand;

public sealed record CreateBrandRequest(
    string Name,
    string? Description,
    bool? IsActive = true
);

public sealed class CreateBrandForm
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool? IsActive { get; set; } = true;
    public IFormFile Logo { get; set; } = default!;
}
