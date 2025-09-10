using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IDepartmentRepository
{
    string Upsert(Department department);
    string AddUser(Guid departmentId, Guid userId, Guid positionId);
    string FindById(string departmentId, out Department? department);
    string GetAll(out List<Department> departments);
    string GetAccessibleDepartmentByUserId(string userId, out List<Department> departments);
    string GetSubDepartments(Guid id, out List<Department> subDepartments);
}