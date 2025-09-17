using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class DepartmentRepository(DBM dbm) : BaseRepository(dbm), IDepartmentRepository
{
    public string Upsert(Department department)
    {
        return DBM.BulkMerge(dbm, new[] { department }.ToDataTable(), "department");
    }

    public string AddUser(Guid departmentId, Guid userId, Guid positionId)
    {
        return DBM.BulkCopy(dbm, new[]
            {
                new
                {
                    DepartmentId = departmentId,
                    UserId = userId,
                    PositionId = positionId,
                }
            }.ToDataTable(),
            "user_department");
    }

    public string FindById(string departmentId, out Department department)
    {
        return DBM_RO.GetOne("usp_Department_GetById", new { DepartmentId = departmentId }, out department);
    }

    public string GetAll(out List<Department> departments)
    {
        return DBM_RO.GetList("usp_Department_GetAll", out departments);
    }

    public string GetAccessibleDepartmentByUserId(string userId, out List<Department> departments)
    {
        return DBM_RO.GetList("usp_Department_GetAccessibleDepartmentByUserId", new { UserId = userId },
            out departments);
    }

    public string GetSubDepartments(Guid id, out List<Department> subDepartments)
    {
        return DBM_RO.GetList("usp_Department_GetSubDepartments", new { Id = id }, out subDepartments);
    }
}
