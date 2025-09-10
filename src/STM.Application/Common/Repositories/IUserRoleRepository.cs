using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IUserRoleRepository
{
    string Upsert(UserRole user);
    string UpsertRange(List<UserRole> userRoles);

    string DeleteByUserId(Guid userId);
    string GetAll(out List<(Guid UserId, Guid RoleId)> userRoles);
}