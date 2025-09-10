using FluentValidation;

namespace STM.Application.Contracts.Department;

public sealed record UpsertDepartmentRequest(
    Guid? DepartmentID,
    Guid? DepartmentParentID,
    string DepartmentName);

public sealed class UpsertDepartmentRequestValidator : AbstractValidator<UpsertDepartmentRequest>
{
    public UpsertDepartmentRequestValidator()
    {
        RuleFor(x => x.DepartmentName)
            .NotEmpty()
            .WithMessage("Tên phòng ban không được để trống")
            .MaximumLength(100)
            .WithMessage("Tên phòng ban không được quá 100 ký tự");
    }
}

public sealed record UpsertDepartmentResponse(Guid Id);