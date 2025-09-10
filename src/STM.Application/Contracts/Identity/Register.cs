using FluentValidation;
using STM.Domain.Enums;

namespace STM.Application.Contracts.Identity;

public sealed record RegisterRequest(
    string CitizenshipId,
    string CitizenshipIdImage,
    DateTimeOffset CitizenshipIdIssueDate,
    string FullName,
    string Email,
    string PhoneNumber,
    DateTimeOffset DateOfBirth,
    Gender Gender,
    string Address
);

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email là bắt buộc")
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
            .WithMessage("Địa chỉ email không hợp lệ");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(?:\+84|84|0)(3|5|7|8|9)[0-9]{8}$")
            .WithMessage("Số điện thoại không hợp lệ")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.CitizenshipId)
            .Matches(@"^\d{9}$|^\d{12}$")
            .WithMessage("Căn cước công dân không hợp lệ");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Tên không được để trống");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Ngày sinh không được để trống")
            .LessThan(DateTime.Now).WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Giới tính không hợp lệ");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Địa chỉ không được để trống");
    }
}