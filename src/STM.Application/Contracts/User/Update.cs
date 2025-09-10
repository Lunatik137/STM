using FluentValidation;
using STM.Domain.Enums;

namespace STM.Application.Contracts.User;

public sealed record UpdateUserRequest(
    Guid Id,
    List<UserDepartmentInfo> Departments,
    List<Guid> RoleIds,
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
    string[] FaceImageUrls,
    AccountStatus Status
);

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(?:\+84|84|0)(3|5|7|8|9)[0-9]{8}$")
            .WithMessage("Số điện thoại không hợp lệ")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.CitizenshipId)
            .NotEmpty()
            .WithMessage("Căn cươớc công dân không được để trống")
            .Matches(@"^\d{9}$|^\d{12}$")
            .WithMessage("Căn cươớc công dân không hợp lệ");

        RuleFor(x => x.FullName)
            .Length(1, 200).WithMessage("Họ và tên quá dài")
            .When(x => !string.IsNullOrEmpty(x.FullName));
    }
}
