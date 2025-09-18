using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Attribute
{
    public record GetAllAttributeRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    Guid? ProductCategoryId = null
    );
    public sealed class GetAllAttributeRequestValidator : AbstractValidator<GetAllAttributeRequest>
    {
        public GetAllAttributeRequestValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0).WithMessage("Số trang phải lớn hơn 0");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Kích thước trang phải lớn hơn 0")
                .LessThanOrEqualTo(100).WithMessage("Kích thước trang không được quá 100");

            RuleFor(x => x.SearchText)
                .MaximumLength(100).WithMessage("Từ khóa tìm kiếm không được quá 100 ký tự");
        }
    }

    public record AttributeVm(
    Guid Id,
    Guid? ProductCategoryId,
    string Name,
    string Description,
    DateTime CreatedAt,
    string? CreatedBy
    );
}
