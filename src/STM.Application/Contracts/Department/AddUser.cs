namespace STM.Application.Contracts.Department;

public sealed record AddUserRequest(Guid DepartmentId, Guid UserId, Guid PositionId);