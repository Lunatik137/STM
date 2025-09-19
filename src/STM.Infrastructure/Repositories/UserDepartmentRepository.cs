using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class UserDepartmentRepository(DBMA dbm) : BaseRepository(dbm), IUserDepartmentRepository
{
    public string UpsertRange(List<UserDepartment> userDepartments)
    {
        return DBM.BulkMerge( userDepartments.ToDataTable(), "user_department");
    }

    public string GetAll(out List<UserDepartment> userDepartments)
    {
        return DBM_RO.GetList("usp_UserDepartment_GetAll", out userDepartments);
    }

    public string FindDepartmentsByUserId(string userId, out List<(Guid PositionId, string PositionName, Department Department)> departments)
    {
        departments = [];
        var msg = DBM_RO.GetList("usp_UserDepartment_GetDepartmentsByUserId",
            new
            {
                UserId = userId
            }, out List<UserDepartmentDto> result);
        if (msg.Length > 0) return msg;

        departments = result.ConvertAll(r => new ValueTuple<Guid, string, Department>(
            r.PositionId,
            r.PositionName,
            new Department
            {
                Id = r.DepartmentId,
                Name = r.Name,
                ParentId = r.ParentId,
                Level = r.Level,
                IsDeleted = r.IsDeleted
            }));
        return string.Empty;
    }

    private sealed class UserDepartmentDto
    {
        public Guid UserId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid PositionId { get; set; }
        public string PositionName { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public bool IsDeleted { get; set; }
    }

    public string DeleteByUserId(Guid userId)
    {
        return DBM.ExecStore("usp_UserDepartment_DeleteByUserId", new { UserId = userId });
    }
}
