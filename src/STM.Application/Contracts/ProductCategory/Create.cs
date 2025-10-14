using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.ProductCategory
{
    public sealed record CreateProductCategoryRequest(
        string Name,
        string Description,
        string? Image,
        Guid? ParentId,
        int? Level
    );

    public sealed class CreateProductCategoryRequestValidator : AbstractValidator<CreateProductCategoryRequest>
    {
        public CreateProductCategoryRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên danh mục không được để trống")
                .MaximumLength(255).WithMessage("Tên danh mục không được quá 255 ký tự");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Mô tả không được quá 1000 ký tự");

            RuleFor(x => x.Image)
                .MaximumLength(1000).WithMessage("Đường dẫn hình ảnh không được quá 1000 ký tự");
            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(1).WithMessage("Cấp độ phải lớn hơn hoặc bằng 1");
                
        }
    }
}
