using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IRoleRepository
{
    string Create(Role role);
    string AddFunctions(Guid roleId, List<Function> functions);
    string Update(Role role);
    string RemoveFunctions(Guid roleId);
    string GetById(string roleId, out Role? role);
    string GetByIdWithFunctions(string roleId, out Role? role);

    string GetAll(
        out List<Role> roles,
        string? roleName = null,
        int status = 0,
        int pageNumber = 0,
        int pageSize = 0);

    string CountAll(out int count, string? roleName = null, int status = 0);
    string FindByUserId(string userId, out List<Role> roles);
    string GetAllRoleType(out List<SystemKey> roleTypes);
}