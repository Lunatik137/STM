namespace STM.Application.Contracts.User;

public sealed record ImportUserRequest(List<UserImportInfo> Users);

public sealed record UserImportInfo(
    string CitizenshipId,
    string Username,
    string FullName,
    string PhoneNumber,
    string Email
);