using FluentValidation;
using STM.Application.Common.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Attribute
{
    public record CreateAttributeRequest(
        Guid? ProductCategoryId,
        string Name,
        string Description
    );
    public sealed class CreateAttributeRequestValidator : AbstractValidator<CreateAttributeRequest>
    {
        private readonly IProductCategoryRepository _productCategoryRepository;

        public CreateAttributeRequestValidator(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên thuộc tính không được để trống")
                .MaximumLength(100).WithMessage("Tên thuộc tính không được quá 100 ký tự");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Mô tả thuộc tính không được để trống")
                .MaximumLength(1000).WithMessage("Mô tả thuộc tính không được quá 1000 ký tự");

            RuleFor(x => x.ProductCategoryId)
                .MustAsync(async (categoryId, ct) =>
                {
                    if (categoryId == null) return true; // Nullable field

                    var result = await _productCategoryRepository.GetById(categoryId.Value);
                    return !result.IsError && result.Value != null;
                })
                .WithMessage("Danh mục sản phẩm không tồn tại")
                .When(x => x.ProductCategoryId.HasValue);
        }
    }
}
