using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using STM.Application.Common.Repositories;
namespace STM.Application.Contracts.AttributeValue
{
    public sealed record CreateAttributeValueRequest(
        string? AttributeId,
        string Val
    );

    public sealed class CreateAttributeValueRequestValidator : AbstractValidator<CreateAttributeValueRequest>
    {
        private readonly IAttributeRepository _attributeRepo;
        public CreateAttributeValueRequestValidator(IAttributeRepository attributeRepo)
        {
            _attributeRepo = attributeRepo;
            RuleFor(x => x.Val)
                .NotEmpty().WithMessage("Giá trị thuộc tính không được để trống")
                .MaximumLength(50).WithMessage("Giá trị thuộc tính không được quá 50 ký tự");

            RuleFor(x => x.AttributeId)
                .Cascade(CascadeMode.Stop) // ⬅️ dừng khi fail rule trước
                .NotEmpty().WithMessage("AttributeId không được để trống")
                .Must(s => Guid.TryParse(s, out _))
                    .WithMessage("AttributeId không đúng định dạng GUID")
                .MustAsync(async (s, ct) => // chỉ vào đây khi đã pass 2 rule trên
                {
                    Guid.TryParse(s, out var id); // chắc chắn true ở đây do rule trước
                    var exists = await _attributeRepo.Exists(id);
                    return !exists.IsError && exists.Value;
                })
                .WithMessage("AttributeId không tồn tại");
        }
    }
}
