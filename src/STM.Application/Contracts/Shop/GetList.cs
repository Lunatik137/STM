using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Shop
{

    public sealed record GetAllShopRequest(int PageNumber = 1, int PageSize = 10, string? SearchText = null);

    public sealed record ShopVm(
        Guid Id,
        Guid UserId,
        string ShopName,
        string? LogoUrl,
        string? Description,
        string? TaxCode,
        string? OwnerFullName,
        int StepCompleted,
        bool IsActive
    );

    public sealed record ShopVM(
        Guid Id,
        string ShopName,
        string? LogoUrl,
        string? Description,
        int FollowersCount,
        DateTime CreatedAt
    );


}
