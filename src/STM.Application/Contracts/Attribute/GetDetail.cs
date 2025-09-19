using FluentValidation;
using STM.Application.Common.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Attribute
{
    public record GetAttributeDetailRequest(Guid Id);
    public sealed class GetAttributeDetailRequestValidator : AbstractValidator<GetAttributeDetailRequest>
    {
        private readonly IAttributeRepository _attributeRepository;

        public GetAttributeDetailRequestValidator(IAttributeRepository attributeRepository)
        {
            _attributeRepository = attributeRepository;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id thuộc tính không được để trống")
                .MustAsync(async (id, ct) =>
                {
                    var result = await _attributeRepository.GetByIdAsync(id);
                    return !result.IsError && result.Value != null;
                })
                .WithMessage("Thuộc tính không tồn tại");
        }
    }
    public record AttributeDetailVm(
    Guid Id,
    Guid? ProductCategoryId,
    string Name,
    string Description
);
}
