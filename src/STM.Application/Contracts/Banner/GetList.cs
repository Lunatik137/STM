using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Banner;

public sealed record GetAllBannerRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    bool? IsActive = null
);

public sealed record BannerVm(
    Guid Id,
    string? Title,
    string? Description,
    string? LinkUrl,
    string ImageUrl,
    int Priority,
    DateTime? StartAt,
    DateTime? EndAt,
    bool IsActive
);
