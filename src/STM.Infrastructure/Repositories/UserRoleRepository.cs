using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class UserRoleRepository(DBMA dbm) : BaseRepository(dbm), IUserRoleRepository
{
    public string Upsert(UserRole user)
    {
        return UpsertRange([user]);
    }

    public string UpsertRange(List<UserRole> userRoles)
    {
        return DBM.BulkMerge(userRoles.ToDataTable(), "p_user_role");
    }

    public string DeleteByUserId(Guid userId)
    {
        return DBM.ExecStore("usp_UserRole_DeleteByUserId", new { UserId = userId });
    }

    public string GetAll(out List<(Guid UserId, Guid RoleId)> userRoles)
    {
        userRoles = [];
        var msg = DBM_RO.GetList("usp_UserRole_GetAll", out List<UserRoleDto> data);
        if (msg.Length > 0) return msg;

        userRoles = data.Select(x => new ValueTuple<Guid, Guid>(x.UserId, x.RoleId)).ToList();
        return string.Empty;
    }



    private class UserRoleDto
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }
}
