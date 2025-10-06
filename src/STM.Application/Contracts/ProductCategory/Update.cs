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
            //RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được để trống");
            //RuleFor(x => x.Name).NotEmpty().WithMessage("Tên danh mục không được để trống");
            //RuleFor(x => x.Description).NotEmpty().WithMessage("Mô tả không được để trống");
            RuleFor(x => x.Level).GreaterThanOrEqualTo(1).When(x => x.Level.HasValue);
        }
    }
}
