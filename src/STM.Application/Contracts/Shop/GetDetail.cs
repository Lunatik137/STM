using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Shop
{
    public sealed record GetShopDetailRequest(
        Guid Id
    );

    public sealed record GetShopByUserIdRequest(
        Guid UserId
    );

    public sealed record ShopDetailVm(
        Guid Id,
        string ShopName,
        string Description,
        string? LogoUrl,
        DateTime CreatedAt,
        int FollowerCount,
        bool IsFollow
    );
}
