using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.ProductCategory
{
    public sealed record UpdateProductCategoryRequest(
     Guid Id,
     string Name,
     string Description,
     string? Image,
     Guid? ParentId,
     int? Level,
        bool Active
    );

    public class UpdateProductCategoryRequestValidator : AbstractValidator<UpdateProductCategoryRequest>
    {
        public UpdateProductCategoryRequestValidator()
        {
            RuleFor(x => x.Level).GreaterThanOrEqualTo(1).When(x => x.Level.HasValue);
        }
    }
}
