using STM.Domain.Enums;

namespace STM.Application.Contracts.User;

public sealed record UserDetailVm(
    Guid Id,
    string CitizenshipId,
    string? CitizenshipIdImage,
    DateTime? CitizenshipIdIssueDate,
    string Username,
    string? FullName,
    string? PhoneNumber,
    DateTime? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Avatar,
    string? Address,
    string? ExternalAccessName,
    AccountStatus Status,
    AccountType AccountType,
    IEnumerable<RoleVm> Roles,
    IEnumerable<UserDepartmentVm> Departments,
    IEnumerable<string> FaceImageUrls
);

public sealed record RoleVm(Guid RoleId, string RoleName);

public sealed record UserDepartmentVm(Guid DepartmentId, string DepartmentName, Guid PositionId, string PositionName);
