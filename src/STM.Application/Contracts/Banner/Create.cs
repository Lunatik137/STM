using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Banner;

public sealed record CreateBannerRequest(
    string? Title,
    string? Description,
    string? LinkUrl,
    string ImageUrl,
    int? Priority,
    DateTime? StartAt,
    DateTime? EndAt,
    bool? IsActive = true
);

public sealed class CreateBannerForm
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? LinkUrl { get; set; }
    public int? Priority { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool? IsActive { get; set; } = true;

    public IFormFile Image { get; set; } = default!; 
}
