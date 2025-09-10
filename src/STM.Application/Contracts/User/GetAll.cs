using STM.Domain.Enums;

namespace STM.Application.Contracts.User;

public sealed record GetAllUserRequest(
    Guid DepartmentId,
    string? TextSearch,
    AccountStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 10);

public sealed record UserVm(
    Guid Id,
    string? Avatar,
    string Username,
    string? FullName,
    string Email,
    string? PhoneNumber,
    string DepartmentName,
    AccountStatus Status,
    List<string> Roles,
    Dictionary<string, bool> ButtonShow
);

public sealed class UserDto
{
    public Guid Id { get; set; }
    public string? Avatar { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public AccountStatus Status { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string DepartmentName { get; set; } = null!;
}
