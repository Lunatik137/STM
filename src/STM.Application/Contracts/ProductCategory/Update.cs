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
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được để trống");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Tên danh mục không được để trống");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Mô tả không được để trống");
            RuleFor(x => x.Level).GreaterThanOrEqualTo(1).When(x => x.Level.HasValue);
        }

        //public UpdateProductCategoryRequestValidator()
        //{
        //    RuleFor(x => x.Id)
        //        .NotEmpty().WithMessage("Id không được để trống")
        //        .Must(id => Guid.TryParse(id.ToString(), out _))
        //        .WithMessage("Id phải là Guid hợp lệ");

        //    RuleFor(x => x.Name)
        //        .NotEmpty().WithMessage("Tên danh mục không được để trống")
        //        .MaximumLength(255).WithMessage("Tên danh mục không được quá 255 ký tự");

        //    RuleFor(x => x.Description)
        //        .NotEmpty().WithMessage("Mô tả không được để trống")
        //        .MaximumLength(1000).WithMessage("Mô tả không được quá 1000 ký tự");

        //    RuleFor(x => x.Image)
        //        .MaximumLength(1000).WithMessage("Đường dẫn hình ảnh không được quá 1000 ký tự")
        //        .Must(uri => string.IsNullOrEmpty(uri) || Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out _))
        //        .WithMessage("Đường dẫn hình ảnh không hợp lệ");

        //    RuleFor(x => x.Level)
        //        .GreaterThanOrEqualTo(1).When(x => x.Level.HasValue)
        //        .WithMessage("Cấp độ phải lớn hơn hoặc bằng 1");

        //    RuleFor(x => x.ParentId)
        //        .Must(id => string.IsNullOrEmpty(id?.ToString()) || Guid.TryParse(id.ToString(), out _))
        //        .WithMessage("ParentId phải là Guid hợp lệ");
        //}
    }
}
