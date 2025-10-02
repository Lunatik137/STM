using FluentValidation;
using STM.Domain.Entities;

namespace STM.Application.Contracts.Product
{
    public sealed record CreateProductRequest(Guid? Id,
    string Name,
    string Description,
    long? Price,
    int? Stock,
    string? Sku,
    string Thumbnail,
    ProductStatus Status,
    string[] Images,
    Guid? CategoryId,

    List<ProductAttributeValueRequest> Attributes
    );



    public sealed class CreateProductValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
    .NotEmpty().WithMessage("Tên sản phẩm là bắt buộc.")
    .MaximumLength(200).WithMessage("Tên sản phẩm không được vượt quá 200 ký tự.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Mô tả sản phẩm là bắt buộc.")
                .MaximumLength(1000).WithMessage("Mô tả sản phẩm không được vượt quá 1000 ký tự.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Giá sản phẩm phải lớn hơn 0.");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Số lượng tồn kho phải lớn hơn hoặc bằng 0.");

            RuleFor(x => x.Sku)
                .NotEmpty().WithMessage("Mã SKU là bắt buộc.")
                .MaximumLength(100).WithMessage("Mã SKU không được vượt quá 100 ký tự.");

            RuleFor(x => x.Thumbnail)
                .NotEmpty().WithMessage("Ảnh thumbnail là bắt buộc.")
                .MaximumLength(500).WithMessage("Đường dẫn ảnh thumbnail không được vượt quá 500 ký tự.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái sản phẩm không hợp lệ.");

            RuleForEach(x => x.Images)
                .NotEmpty().WithMessage("Đường dẫn ảnh không được để trống.")
                .MaximumLength(500).WithMessage("Đường dẫn ảnh không được vượt quá 500 ký tự.");

        }
    }

    public sealed record CreateProductResponse(Guid Id);

    public sealed record ProductAttributeValueRequest(
    Guid AttributeId,
    string Value
);

    public sealed record ProductAttributeGetByIdRequest(Guid _ProductId);

    public sealed class ProductAttributeResponse
    {
        public Guid? AttributeId { get; set; }

        public string Value { get; set; } = null!;

        public string Name { get; set; } = null!;
    }
}
