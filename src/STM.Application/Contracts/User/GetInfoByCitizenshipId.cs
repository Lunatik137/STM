namespace STM.Application.Contracts.User;

public sealed record GetInfoByCitizenshipIdRequest(string CitizenshipId);

public sealed record GetInfoByCitizenshipIdResponse(string? PhoneNumber, string? Email);