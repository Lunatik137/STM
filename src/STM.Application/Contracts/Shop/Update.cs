using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Shop
{
    // 🟢 Update thông tin cơ bản
    public sealed record UpdateShopBasicRequest(
        Guid Id,
        string ShopName,
        string? LogoUrl,
        string? Description,
        Guid? AddressId,
        bool? IsActive
    );

    public sealed class UpdateShopBasicRequestValidator : AbstractValidator<UpdateShopBasicRequest>
    {
        public UpdateShopBasicRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.ShopName)
                .NotEmpty().WithMessage("Tên cửa hàng không được để trống")
                .MaximumLength(255);
        }
    }

    // 🟢 Update thông tin thuế
    public sealed record UpdateShopTaxRequest(
        Guid Id,
        string? BusinessType,
        string? BusinessName,
        string? BusinessAddress,
        string? EmailForInvoice,
        string? TaxCode,
        string? LicenseFileUrl
    );

    public sealed class UpdateShopTaxRequestValidator : AbstractValidator<UpdateShopTaxRequest>
    {
        public UpdateShopTaxRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.TaxCode).MaximumLength(50);
        }
    }

    // 🟢 Update thông tin định danh
    public sealed record UpdateShopIdentityRequest(
        Guid Id,
        string? Nationality,
        string? IdentityType,
        string? IdentityNumber,
        string? FullName,
        string? IdentityImageUrl,
        string? FaceRecognitionUrl
    );

    public sealed class UpdateShopIdentityRequestValidator : AbstractValidator<UpdateShopIdentityRequest>
    {
        public UpdateShopIdentityRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.FullName)
                .MaximumLength(255).WithMessage("Họ tên không được quá 255 ký tự");
        }
    }

    // 🟢 Update bước hoàn thành
    public sealed record UpdateShopStepRequest(
        Guid Id,
        int StepCompleted
    );

    public sealed class UpdateShopStepRequestValidator : AbstractValidator<UpdateShopStepRequest>
    {
        public UpdateShopStepRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.StepCompleted)
                .InclusiveBetween(0, 5).WithMessage("StepCompleted phải nằm trong khoảng 0-5");
        }
    }

    public sealed record UpdateShopApprovalRequest(
    Guid Id,
    string ApprovalStatus,   // Approved | Rejected
    string? ApprovalNote
    );

    public sealed class UpdateShopApprovalRequestValidator : AbstractValidator<UpdateShopApprovalRequest>
    {
        public UpdateShopApprovalRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.ApprovalStatus)
                .Must(x => x == "Approved" || x == "Rejected")
                .WithMessage("ApprovalStatus chỉ được là 'Approved' hoặc 'Rejected'");
        }
    }
}
