using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Application.Common.Repositories.Models;
using STM.Application.Contracts.User;
using STM.Domain.Entities;
using STM.Domain.Enums;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class UserRepository(DBMA dbm) : BaseRepository(dbm), IUserRepository
{
    public string Upsert(User user)
    {
        return Upsert([user]);
    }

    public string Upsert(List<User> users)
    {
        return DBM.BulkMerge( users.ToDataTable(), "user");
    }

    public string GetAll(
        out List<UserDto> users,
        string userId,
        string departmentId)
    {
        return DBM_RO.GetList("usp_User_GetAll", new
        {
            UserId = userId,
            DepartmentId = departmentId
        }, out users);
    }

    public string GetAllGuest(
        string? username,
        AccountStatus? status,
        int pageNumber,
        int pageSize,
        out List<User> users,
        out int total)
    {
        return Paging.ExecByStoreMySQLGuid(
            "usp_Guest_GetAll",
            "u.Id",
            new
            {
                Username = username,
                Status = (int?)status ?? -1,
                CurrentPage = pageNumber,
                PageSize = pageSize
            },
            out users,
            out total);
    }

    public string GetAccessibleUsers(out List<User> users, string userId)
    {
        return DBM_RO.GetList("usp_User_GetAccessibleUsers", new { UserId = userId }, out users);
    }

    public string FindById(string userId, out User? user)
    {
        return DBM_RO.GetOne("usp_User_GetById", new { UserId = userId }, out user);
    }

    public string FindByIds(List<string> userIds, out List<User> users)
    {
        return DBM_RO.GetList("usp_User_GetByIds", new { UserIds = string.Join(",", userIds) }, out users);
    }

    public string FindByCitizenshipId(string citizenshipId, out User? user)
    {
        return DBM_RO.GetOne("usp_User_GetByCitizenshipId", new { CitizenshipId = citizenshipId }, out user);
    }

    public string FindByExternalUserName(string externalUsername, out User? user)
    {
        return DBM_RO.GetOne("usp_User_GetByExternalUsername", new { ExternalUsername = externalUsername }, out user);
    }

    public string FindByUsername(string username, out User? user)
    {
        return DBM_RO.GetOne("usp_User_GetByUsername", new { Username = username }, out user);
    }

    public string FindByEmail(string email, out User? user)
    {
        return DBM_RO.GetOne("usp_User_GetByEmail", new { Email = email }, out user);
    }

    public string FindByDepartmentId(Guid? departmentId, out List<User> users)
    {
        return DBM_RO.GetList("usp_User_GetByDepartmentId", new { DepartmentId = departmentId }, out users);
    }

    public string IsCitizenshipIdUnique(string citizenshipId, out bool isUnique)
    {
        isUnique = false;
        var msg = DBM.ExecStore("usp_User_IsCitizenshipIdUnique", new { CitizenshipId = citizenshipId },
            out int isCIdUnique);
        if (msg.Length > 0) return msg;

        isUnique = isCIdUnique == 1;
        return "";
    }

    public string IsEmailUnique(string email, out bool isUnique)
    {
        isUnique = false;
        var msg = DBM.ExecStore("usp_User_IsEmailUnique", new { Email = email }, out int isEmailUnique);
        if (msg.Length > 0) return msg;

        isUnique = isEmailUnique == 1;
        return "";
    }

    public string IsAccessProfileNameUnique(string accessProfileName, out bool isUnique)
    {
        isUnique = false;
        var msg = DBM.ExecStore("usp_User_IsAccessProfileNameUnique", new { AccessProfileName = accessProfileName },
            out int isNameUnique);
        if (msg.Length > 0) return msg;

        isUnique = isNameUnique == 1;
        return "";
    }

    public string FindByName(
        string keyword,
        string phoneNumber,
        string departmentId,
        int currentPage,
        int pageSize,
        out List<UserFindByNameDto> users,
        out int total)
    {
        return Paging.ExecByStoreMySQLGuid(
            "usp_User_GetByName",
            "u.Id",
            new
            {
                Keyword = keyword,
                PhoneNumber = phoneNumber,
                DepartmentId = departmentId,
                CurrentPage = currentPage,
                PageSize = pageSize
            },
            out users,
            out total);
    }

    public string AddRefreshToken(RefreshToken refreshToken)
    {
        return DBM.BulkCopy( new[] { refreshToken }.ToDataTable(), "refresh_token");
    }

    public string FindRefreshToken(string token, out RefreshToken? refreshToken)
    {
        return DBM_RO.GetOne("usp_RefreshToken_GetByToken", new { Token = token }, out refreshToken);
    }

    public string UpdateRefreshToken(RefreshToken refreshToken)
    {
        return DBM.BulkMerge(new[] { refreshToken }.ToDataTable(), "refresh_token");
    }

    public string InvalidateToken(string? userId)
    {
        return DBM.ExecStore("usp_RefreshToken_InvalidateByUserId", new { UserId = userId });
    }
}
