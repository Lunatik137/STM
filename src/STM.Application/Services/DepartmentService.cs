using BSS;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Department;
using STM.Domain.Constant;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IDepartmentService
{
    public string GetAll(out PaginatedListWithPermissions<DepartmentVm> result);
    string Upsert(UpsertDepartmentRequest request, out UpsertDepartmentResponse response);
    public string Delete(Guid id);
    public string GetAllForComboBox(out List<DepartmentComboBoxVm> result);
    string AddUser(AddUserRequest request);
}

public class DepartmentService : IDepartmentService
{
    private readonly IUser _user;
    private readonly IRoleService _roleService;
    private readonly IUserRepository _userRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(
        IUser user,
        IRoleService roleService,
        IUserRepository userRepository,
        IDepartmentRepository departmentRepository
    )
    {
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _roleService = roleService;
        _user = user;
    }

    public string Upsert(UpsertDepartmentRequest request, out UpsertDepartmentResponse response)
    {
        response = null!;
        var isCreate = true;

        var msg = _departmentRepository.GetAll(out var departments);
        if (msg.Length > 0) return msg;

        var department = new Department
        {
            Name = request.DepartmentName.Trim(),
            CreatedBy = _user.Id,
            LastUpdatedBy = _user.Id
        };

        if (request.DepartmentParentID != null)
        {
            var parentDepartment = departments.FirstOrDefault(d => d.Id == request.DepartmentParentID);
            if (parentDepartment == null)
                return $"Không tồn tại phòng ban cha có Id: {request.DepartmentParentID}".ToMessageForUser();

            department.ParentId = request.DepartmentParentID;
            department.Level = parentDepartment.Level + 1;
        }
        else
        {
            department.Level = 1;
        }

        if (request.DepartmentID != Guid.Empty && request.DepartmentID != null)
        {
            var existingDepartment = departments.FirstOrDefault(d => d.Id == request.DepartmentID);
            if (existingDepartment is null)
                return $"Không tồn tại phòng ban có mã {request.DepartmentID}".ToMessageForUser();

            isCreate = false;
            department.Id = existingDepartment.Id;
        }
        else
        {
            department.Id = Guid.CreateVersion7();
        }

        msg = _departmentRepository.Upsert(department);
        if (msg.Length > 0) return msg;

        Log.WriteHistoryLog(
            isCreate ? $"Thêm phòng ban: {department.Name}" : $"Sửa phòng ban: {request.DepartmentName}",
            department.Id,
            _user.Id.ToGuid(Guid.Empty));

        response = new UpsertDepartmentResponse(department.Id);
        return string.Empty;
    }

    public string GetAll(out PaginatedListWithPermissions<DepartmentVm> result)
    {
        result = new PaginatedListWithPermissions<DepartmentVm>(0, [], []);
        var msg = _departmentRepository.GetAccessibleDepartmentByUserId(_user.Id!, out var departments);
        if (msg.Length > 0) return msg;

        var permission = CheckPermission(_user.Id!);

        result = new PaginatedListWithPermissions<DepartmentVm>(
            departments.Count,
            departments
                .Where(d => d.IsDeleted == false)
                .OrderBy(d => d.Level)
                .ThenBy(d => d.Name)
                .Select(d => new DepartmentVm(d.Id, d.ParentId, d.Name, d.Level))
                .ToList(),
            permission
        );
        return string.Empty;
    }

    private Dictionary<string, bool> CheckPermission(string userId)
    {
        return new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(userId, Category.Department, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0
                && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(userId, Category.Department, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0
                && isCreate
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(userId, Category.Department, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0
                && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(userId, Category.Department, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0
                && isDelete
            }
        };
    }

    public string AddUser(AddUserRequest request)
    {
        var msg = _departmentRepository.FindById(request.DepartmentId.ToString(), out var department);
        if (msg.Length > 0) return msg;
        if (department is null) return "Phòng ban không tồn tại".ToMessageForUser();

        msg = _userRepository.FindById(request.UserId.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "Người dùng không tồn tại".ToMessageForUser();

        msg = _departmentRepository.AddUser(request.DepartmentId, request.UserId, request.PositionId);
        return msg.Length > 0 ? msg : string.Empty;
    }

    public string GetUserFromDepartment(GetUsersRequest request, out PaginatedListWithPermissions<UserVm> response)
    {
        response = null!;
        var msg = _userRepository.FindByDepartmentId(request.DepartmentId, out var users);
        if (msg.Length > 0) return msg;

        response = new PaginatedListWithPermissions<UserVm>(
            users.Count,
            users.Select(u => new UserVm(
                    u.Id,
                    u.Username,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber
                ))
                .Skip((request.CurrentPage - 1) * request.PageSize)
                .Take(request.PageSize).ToList(),
            []
        );
        return string.Empty;
    }

    public string Delete(Guid id)
    {
        var msg = _departmentRepository.FindById(id.ToString(), out var department);
        if (msg.Length > 0) return msg;
        if (department is null) return "Phòng ban không tồn tại".ToMessageForUser();

        msg = _departmentRepository.GetSubDepartments(id, out var subDepartments);
        if (msg.Length > 0) return msg;
        if (subDepartments.Count > 0 && subDepartments.Any(sd => !sd.IsDeleted))
            return "Không thể xóa phòng ban có chứa phòng ban con".ToMessageForUser();

        department.IsDeleted = true;
        department.LastUpdatedAt = DateTime.UtcNow;
        department.LastUpdatedBy = _user.Id;

        return
            _departmentRepository.Upsert(department);
    }

    public string GetAllForComboBox(out List<DepartmentComboBoxVm> result)
    {
        result = [];
        var msg = _departmentRepository.GetAll(out var departments);
        if (msg.Length > 0) return msg;

        result = departments
            .OrderBy(p => p.Level)
            .ThenBy(p => p.Name)
            .Select(p => new DepartmentComboBoxVm(
                p.Id,
                p.ParentId,
                p.Level,
                p.Name))
            .ToList();
        return msg;
    }
}
