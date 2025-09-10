namespace STM.Application.Contracts.Department;

public sealed record GetUsersRequest(Guid? DepartmentId, int CurrentPage = 1, int PageSize = 10);

public sealed record UserVm(
    Guid Id,
    string Username,
    string? FullName,
    string? Email,
    string? PhoneNumber
);