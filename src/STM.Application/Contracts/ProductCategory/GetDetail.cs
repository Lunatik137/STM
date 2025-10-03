using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.ProductCategory
{
    public sealed record GetProductCategoryDetailRequest(
     Guid Id
    );

    public sealed record ProductCategoryDetailVm(
     Guid Id,
     string Name,
     string Description,
     string? Image,
     Guid? ParentId,
     int? Level,
        bool HasChild,
        bool Active
    );
}
