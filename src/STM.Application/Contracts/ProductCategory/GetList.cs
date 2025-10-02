using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.ProductCategory
{
    public sealed record GetAllProductCategoryRequest(int PageNumber = 1, int PageSize = 10, string? SearchText = null, int? Level = null, Guid? ParentId = null);

    public sealed record ProductCategoryVm(
        Guid Id,
        string Name,
        string Description,
        string? Image,
        int? Level,
        bool HasChild,
        bool Active
    );

    public sealed record GetTreeProductCategoryRequest(int PageNumber = 1, int PageSize = 10);
    public sealed record ProductCategoryTreeVm(
        Guid Id,
        Guid? ParentId,
        string Name,
        string Description,
        string? Image,
        int? Level,
        bool HasChild,
        bool Active,
        List<ProductCategoryTreeVm>? Children = null
    );
}
