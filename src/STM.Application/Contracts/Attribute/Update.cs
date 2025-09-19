using FluentValidation;
using STM.Application.Common.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Attribute
{
    public record UpdateAttributeRequest(
       Guid Id,
       Guid? ProductCategoryId,
       string Name,
       string Description
   );

    public sealed class UpdateAttributeRequestValidator : AbstractValidator<UpdateAttributeRequest>
    {
        private readonly IAttributeRepository _attributeRepository;
        private readonly IProductCategoryRepository _productCategoryRepository;

        public UpdateAttributeRequestValidator(
            IAttributeRepository attributeRepository,
            IProductCategoryRepository productCategoryRepository)
        {
            _attributeRepository = attributeRepository;
            _productCategoryRepository = productCategoryRepository;

            RuleFor(x => x.Id)
                .MustAsync(async (id, ct) =>
                {
                    var result = await _attributeRepository.GetByIdAsync(id);
                    return !result.IsError && result.Value != null;
                })
                .WithMessage("Thuộc tính không tồn tại");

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
