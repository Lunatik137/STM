using STM.Domain.Enums;

namespace STM.Application.Contracts.Identity;

public record UserInfoVm(
    Guid Id,
    string CitizenshipId,
    string? CitizenshipIdImage,
    DateTime? CitizenshipIdIssueDate,
    string? Username,
    string? FullName,
    string? PhoneNumber,
    DateTime? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Avatar,
    string? Address,
    string? ExternalAccessName,
    bool ForcePasswordChange,
    bool IsDetailRequired,
    AccountStatus Status,
    AccountType AccountType,
    IEnumerable<UserRoleVm> Roles,
    IEnumerable<UserDepartmentVm> Departments,
    IEnumerable<string> FaceImageUrls
);

public record UserRoleVm(int Type, string Id, string Name);

public record UserDepartmentVm(
    string Id,
    string Name,
    Guid PositionId,
    string PositionName
);