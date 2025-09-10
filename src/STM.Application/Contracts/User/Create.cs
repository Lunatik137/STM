using FluentValidation;
using STM.Domain.Enums;

namespace STM.Application.Contracts.User;

public sealed record CreateUserRequest(
    List<UserDepartmentInfo> Departments,
    List<Guid> RoleIds,
    string CitizenshipId,
    string CitizenshipIdImage,
    DateTimeOffset CitizenshipIdIssueDate,
    string Email,
    string ExternalAccessName,
    string FullName,
    DateTimeOffset DateOfBirth,
    Gender Gender,
    string PhoneNumber,
    string Avatar,
    string Address,
    AccountStatus Status,
    string[] FaceImageUrls
);

public sealed record UserDepartmentInfo(
    Guid DepartmentId,
    Guid PositionId
);

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
            .WithMessage("Địa chỉ email không hợp lệ")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(?:\+84|84|0)(3|5|7|8|9)[0-9]{8}$")
            .WithMessage("Số điện thoại không hợp lệ")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.CitizenshipId)
            .NotEmpty()
            .WithMessage("Căn cươớc công dân không được để trống")
            .Matches(@"^\d{9}$|^\d{12}$")
            .WithMessage("Căn cươớc công dân không hợp lệ");

        RuleFor(x => x.FaceImageUrls)
            .NotEmpty()
            .Must(urls => urls.Length == 5)
            .WithMessage("Phải có 5 ảnh khuôn mặt");
    }
}

public sealed record CreateUserResponse(Guid Id);
