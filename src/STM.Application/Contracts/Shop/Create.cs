using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Shop
{
    public sealed record CreateShopRequest(
        Guid UserId,
        string ShopName,
        string? LogoUrl,
        string? Description,
        Guid? AddressId
    );

    public sealed class CreateShopRequestValidator : AbstractValidator<CreateShopRequest>
    {
        public CreateShopRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId không được để trống");

            RuleFor(x => x.ShopName)
                .NotEmpty().WithMessage("Tên cửa hàng không được để trống")
                .MaximumLength(255).WithMessage("Tên cửa hàng không được quá 255 ký tự");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Mô tả không được quá 1000 ký tự");
        }
    }
}
