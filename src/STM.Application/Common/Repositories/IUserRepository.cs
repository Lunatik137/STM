using STM.Application.Common.Repositories.Models;
using STM.Application.Contracts.User;
using STM.Domain.Entities;
using STM.Domain.Enums;

namespace STM.Application.Common.Repositories;

public interface IUserRepository
{
    string Upsert(User user);
    string Upsert(List<User> users);
    string GetAll(out List<UserDto> users, string userId, string departmentId);

    string GetAllGuest(
        string? username,
        AccountStatus? status,
        int pageNumber,
        int pageSize,
        out List<User> users,
        out int total);

    string GetAccessibleUsers(out List<User> users, string userId);

    string FindById(string userId, out User? user);
    string FindByIds(List<string> userIds, out List<User> users);
    string FindByCitizenshipId(string citizenshipId, out User? user);
    string FindByExternalUserName(string externalUsername, out User? user);
    string FindByUsername(string username, out User? user);
    string FindByEmail(string email, out User? user);
    string FindByDepartmentId(Guid? departmentId, out List<User> users);

    string IsCitizenshipIdUnique(string citizenshipId, out bool isUnique);
    string IsEmailUnique(string email, out bool isUnique);
    string IsAccessProfileNameUnique(string accessProfileName, out bool isUnique);

    string FindByName(
        string keyword,
        string phoneNumber,
        string departmentId,
        int currentPage,
        int pageSize,
        out List<UserFindByNameDto> users,
        out int total);

    string AddRefreshToken(RefreshToken refreshToken);
    string FindRefreshToken(string token, out RefreshToken? refreshToken);
    string UpdateRefreshToken(RefreshToken refreshToken);
    string InvalidateToken(string? userId);
}