using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IUserDepartmentRepository
{
    string UpsertRange(List<UserDepartment> userDepartments); // Update + Insert = Up + sert
    string GetAll(out List<UserDepartment> userDepartments);

    string FindDepartmentsByUserId(
        string userId,
        out List<(Guid PositionId, string PositionName, Department Department)> departments);

    string DeleteByUserId(Guid userId);
}