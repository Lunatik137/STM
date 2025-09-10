using FluentValidation;
using STM.Domain.Enums;

namespace STM.Application.Contracts.Identity;

public sealed record UpdateUserInfoRequest(
    string CitizenshipId,
    string CitizenshipIdImage,
    DateTimeOffset CitizenshipIdIssueDate,
    string ExternalAccessName,
    string FullName,
    DateTimeOffset DateOfBirth,
    Gender Gender,
    string PhoneNumber,
    string Avatar,
    string Address,
    string[] FaceImageUrls
);

public sealed class UpdateUserInfoRequestValidator : AbstractValidator<UpdateUserInfoRequest>
{
    public UpdateUserInfoRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(?:\+84|84|0)(3|5|7|8|9)[0-9]{8}$")
            .WithMessage("Số điện thoại không hợp lệ")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.CitizenshipId)
            .NotEmpty()
            .WithMessage("Căn cước công dân không được để trống")
            .Matches(@"^\d{9}$|^\d{12}$")
            .WithMessage("Căn cươớc công dân không hợp lệ");

        RuleFor(x => x.CitizenshipIdImage)
            .MaximumLength(255).WithMessage("Ảnh CCCD quá dài")
            .When(x => !string.IsNullOrEmpty(x.CitizenshipIdImage));

        RuleFor(x => x.FullName)
            .Length(1, 200).WithMessage("Họ và tên quá dài")
            .When(x => !string.IsNullOrEmpty(x.FullName));

        RuleFor(x => x.Address)
            .Length(1, 500).WithMessage("Họ và tên quá dài")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.Avatar)
            .MaximumLength(500).WithMessage("Avatar quá dài")
            .When(x => !string.IsNullOrEmpty(x.Avatar));

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Giới tính không hợp lệ");

        RuleFor(x => x.DateOfBirth)
            .LessThan(DateTime.Now).WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

        RuleFor(x => x.CitizenshipIdIssueDate)
            .Must(date => date.TimeOfDay == TimeSpan.Zero)
            .WithMessage("Chỉ nhập ngày/tháng/năm, không nhập giờ cho ngày cấp CCCD");
    }
}