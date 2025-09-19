using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.AttributeValue
{
    public sealed record UpdateAttributeValueRequest(
        string Id,
        string? AttributeId,
        string Val
    );

    public sealed record BulkMergeAttributeValueRequest(
        string Id,
        string? AttributeId,
        string Val,
        bool IsDeleted
    );

    public sealed class UpdateAttributeValueRequestValidator : AbstractValidator<UpdateAttributeValueRequest>
    {
        private readonly IAttributeRepository _attributeRepo;
        private readonly IAttributeValueRepository _attributeValueRepo;

        public UpdateAttributeValueRequestValidator(
            IAttributeRepository attributeRepo,
            IAttributeValueRepository attributeValueRepo)
        {
            _attributeRepo = attributeRepo;
            _attributeValueRepo = attributeValueRepo;

            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Id không được để trống")
                .Must(s => Guid.TryParse(s, out _)).WithMessage("Id không đúng định dạng GUID")
                .MustAsync(async (s, ct) =>
                {
                    Guid.TryParse(s, out var id);
                    var got = await _attributeValueRepo.GetById(id);
                    return !got.IsError && got.Value is not null;
                })
                .WithMessage("Id không tồn tại");

            RuleFor(x => x.Val)
                .NotEmpty().WithMessage("Giá trị thuộc tính không được để trống")
                .MaximumLength(50).WithMessage("Giá trị thuộc tính không được quá 50 ký tự");

            RuleFor(x => x.AttributeId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("AttributeId không được để trống")
                .Must(s => Guid.TryParse(s, out _)).WithMessage("AttributeId không đúng định dạng GUID")
                .MustAsync(async (s, ct) =>
                {
                    Guid.TryParse(s, out var id);
                    var exists = await _attributeRepo.Exists(id);
                    return !exists.IsError && exists.Value;
                })
                .WithMessage("AttributeId không tồn tại");
        }
    }

    public sealed class BulkMergeAttributeValueRequestValidator : AbstractValidator<BulkMergeAttributeValueRequest>
    {
        private readonly IAttributeRepository _attributeRepo;

        public BulkMergeAttributeValueRequestValidator(
            IAttributeRepository attributeRepo,
            IAttributeValueRepository attributeValueRepo)
        {
            _attributeRepo = attributeRepo;

            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Id không được để trống")
                .Must(s => Guid.TryParse(s, out _)).WithMessage("Id không đúng định dạng GUID");

            RuleFor(x => x.Val)
                .NotEmpty().WithMessage("Giá trị thuộc tính không được để trống")
                .MaximumLength(50).WithMessage("Giá trị thuộc tính không được quá 50 ký tự");

            RuleFor(x => x.AttributeId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("AttributeId không được để trống")
                .Must(s => Guid.TryParse(s, out _)).WithMessage("AttributeId không đúng định dạng GUID")
                .MustAsync(async (s, ct) =>
                {
                    Guid.TryParse(s, out var id);
                    var exists = await _attributeRepo.Exists(id);
                    return !exists.IsError && exists.Value;
                })
                .WithMessage("AttributeId không tồn tại");
        }
    }
}
