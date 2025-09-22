using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Domain.Common;
using STM.Domain.Entities;
using STM.Domain.Enums;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class RoleRepository(DBMA dbm) : BaseRepository(dbm), IRoleRepository
{
    public string Create(Role role)
    {
        return DBM.BulkCopy( new[] { role }.ToDataTable(), "p_role");
    }

    public string AddFunctions(Guid roleId, List<Function> functions)
    {
        return DBM.BulkMerge( functions.Select(f => new
        {
            RoleId = roleId,
            FunctionId = f.Id
        })
                .ToList()
                .ToDataTable(),
            "p_role_function");
    }

    public string Update(Role role)
    {
        return DBM.BulkMerge(new[] { role }.ToDataTable(), "p_role");
    }

    public string RemoveFunctions(Guid roleId)
    {
        return DBM.ExecStore("usp_Role_DeleteFunctionsByRoleId", new { RoleId = roleId });
    }

    public string GetById(string roleId, out Role? role)
    {
        return DBM_RO.GetOne("usp_Role_GetById", new { RoleId = roleId }, out role);
    }

    public string GetByIdWithFunctions(string roleId, out Role? role)
    {
        var msg = GetById(roleId, out role);
        if (msg.Length > 0 || role is null) return msg;

        msg = DBM_RO.GetList("usp_Function_GetByRoleId", new { RoleId = roleId },
            out List<Function> functions);
        if (msg.Length > 0) return msg;

        role.Functions = functions;
        return string.Empty;
    }

    public string GetAll(
        out List<Role> roles,
        string? roleName = null,
        int status = 0,
        int pageNumber = 0,
        int pageSize = 0)
    {
        roles = [];
        var msg = DBM_RO.GetList("usp_Role_GetAll", new
        {
            RoleName = roleName,
            Status = status,
            PageNumber = pageNumber,
            PageSize = pageSize
        },
            out List<RoleDto> data);
        if (msg.Length > 0) return msg;

        roles = data.Select(x => new Role
        {
            Id = x.Id,
            EntityId = x.EntityId,
            Name = x.Name,
            Description = x.Description,
            Type = x.Type,
            Status = x.Status,
            IsDeleted = x.IsDeleted,
            Functions = x.FunctionIds?.Split(',').Select(fId => new Function { Id = int.Parse(fId) }).ToList() ?? [],
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            LastUpdatedAt = x.LastUpdatedAt,
            LastUpdatedBy = x.LastUpdatedBy
        }).ToList();
        return string.Empty;
    }

    public class RoleDto : AuditableEntity<int>
    {
        public Guid EntityId { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Type { get; set; }
        public RoleStatus Status { get; set; }
        public bool IsDeleted { get; set; }
        public string? FunctionIds { get; set; }
    }

    public string CountAll(
        out int count,
        string? roleName = null,
        int status = 0)
    {
        return DBM.ExecStore("usp_Role_CountAll", new
        {
            RoleName = roleName,
            Status = status
        }, out count);
    }

    public string FindByUserId(string userId, out List<Role> roles)
    {
        return DBM_RO.GetList("usp_Role_FindByUserId", new { UserId = userId }, out roles);
    }

    public string GetAllRoleType(out List<SystemKey> roleTypes)
    {
        return DBM_RO.GetList("usp_SystemKey_GetById", new
        {
            Id = 6
        }, out roleTypes);
    }
}
