using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Banner;

public sealed record GetBannerDetailRequest(Guid Id);

public sealed record BannerDetailVm(
    Guid Id,
    string? Title,
    string? Description,
    string? LinkUrl,
    string ImageUrl,
    int Priority,
    DateTime? StartAt,
    DateTime? EndAt,
    bool IsActive,
    DateTime CreatedAt,
    string? CreatedBy,
    DateTime LastUpdatedAt,
    string? LastUpdatedBy
);
