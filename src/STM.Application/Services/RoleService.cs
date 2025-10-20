using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Role;
using STM.Domain.Constant;
using STM.Domain.Entities;
using STM.Domain.Enums;

namespace STM.Application.Services;

public interface IRoleService
{
    string Create(CreateRoleRequest request, out Role response);
    string Update(UpdateRoleRequest request);
    string Delete(DeleteRoleRequest request);
    string GetAll(GetAllRoleRequest request, out PaginatedListWithPermissions<RoleVm> response);
    string GetAll(out List<LookupVm> response);
    string GetDetail(GetRoleDetailRequest request, out RoleDetailVm response);
    string HasFunction(string userId, int categoryId, string type, out bool hasFunction);
    Task<ErrorOr<List<UserRole>>> GetRolesByUserId(string v);
}

public class RoleService : IRoleService
{
    private readonly IUser _user;
    private readonly IUnitOfWork _uow;

    public RoleService(IUser user, IUnitOfWork uow)
    {
        _user = user;
        _uow = uow;
    }

    public string Create(CreateRoleRequest request, out Role response)
    {
        response = null!;
        var msg = _uow.Functions.GetAll(out var functions);
        if (msg.Length > 0) return msg;

        var role = new Role
        {
            Name = request.Name,
            Description = request.Description,
            Status = RoleStatus.Active,
            Type = request.Type,
            Functions = functions.Where(f => request.FunctionIds.Contains(f.Id)).ToList(),
            CreatedBy = _user.Id,
            LastUpdatedBy = _user.Id
        };

        try
        {
            _uow.Begin();

            msg = _uow.Roles.Create(role);
            if (msg.Length > 0) return msg;

            msg = _uow.Roles.AddFunctions(role.EntityId, role.Functions);
            if (msg.Length > 0) return msg;

            _uow.Commit();

            response = role;
            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _uow.Rollback();
        }
    }

    public string Update(UpdateRoleRequest request)
    {
        var msg = _uow.Roles.GetById(request.RoleId, out var role);
        if (msg.Length > 0) return msg;
        if (role is null) return "Không tìm thấy nhóm quyền".ToMessageForUser();

        msg = _uow.Functions.GetAll(out var functions);
        if (msg.Length > 0) return msg;

        role.Name = request.Name;
        role.Description = request.Description;
        role.Type = request.Type;
        role.Status = request.Status;
        role.IsDeleted = request.IsDeleted;
        role.Functions = functions.Where(f => request.FunctionIds.Contains(f.Id)).ToList();
        role.LastUpdatedAt = DateTime.UtcNow;
        role.LastUpdatedBy = _user.Id;

        try
        {
            _uow.Begin();

            msg = _uow.Roles.Update(role);
            if (msg.Length > 0) return msg;

            msg = _uow.Roles.RemoveFunctions(role.EntityId);
            if (msg.Length > 0) return msg;

            msg = _uow.Roles.AddFunctions(role.EntityId, role.Functions);
            if (msg.Length > 0) return msg;

            _uow.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _uow.Rollback();
        }
    }

    public string Delete(DeleteRoleRequest request)
    {
        var msg = _uow.Roles.GetById(request.RoleId, out var role);
        if (msg.Length > 0) return msg;
        if (role is null) return "Không tìm thấy nhóm quyền".ToMessageForUser();

        role.IsDeleted = true;
        role.LastUpdatedAt = DateTime.UtcNow;
        role.LastUpdatedBy = _user.Id;
        return _uow.Roles.Update(role);
    }

    public string GetAll(GetAllRoleRequest request, out PaginatedListWithPermissions<RoleVm> response)
    {
        response = null!;
        var msg = _uow.Roles.GetAll(
            out var data,
            request.RoleName,
            (int)request.Status,
            request.CurrentPage,
            request.PageSize);
        if (msg.Length > 0) return msg;

        msg = _uow.Roles.CountAll(out var count, request.RoleName, (int)request.Status);
        if (msg.Length > 0) return msg;

        msg = _uow.Functions.GetAll(out var functions);
        if (msg.Length > 0) return msg;

        msg = _uow.Functions.GetAllCategories(out var functionCategories);
        if (msg.Length > 0) return msg;

        var categories = functions.Join(
            functionCategories,
            f => f.CategoryId,
            fc => fc.Id,
            (f, fc) => new
            {
                fc.Id,
                fc.Description,
                FunctionId = f.Id,
                FunctionDescription = f.Description
            }
        );

        msg = CheckPermission(_user.Id!, out var buttonShow);
        if (msg.Length > 0) return msg;

        response = new PaginatedListWithPermissions<RoleVm>(
            count,
            data.Select(role => new RoleVm(
                role.EntityId,
                role.Name,
                role.Description,
                role.Type,
                role.Status,
                role.IsDeleted,
                role.Functions
                    .Select(f => f.Id)
                    .Join(categories,
                        fId => fId,
                        c => c.FunctionId,
                        (fId, c) => c)
                    .GroupBy(
                        fc => new { fc.Id, fc.Description },
                        fc => new { fc.FunctionId, fc.FunctionDescription },
                        (category, functionInfos) => new FunctionCategoryInfoVm(
                            category.Id,
                            category.Description,
                            functionInfos
                                .Select(x => new FunctionInfoVm(
                                    x.FunctionId,
                                    x.FunctionDescription))
                                .ToList()
                        )
                    ).ToList()
            )).ToList(),
            buttonShow);
        return string.Empty;
    }

    public string GetAll(out List<LookupVm> response)
    {
        response = [];

        var msg = _uow.Roles.GetAll(out var data, null, (int)RoleStatus.Active);
        if (msg.Length > 0) return msg;

        response = data.ConvertAll(x => new LookupVm(x.EntityId.ToString(), x.Name));
        return string.Empty;
    }

    public string GetDetail(GetRoleDetailRequest request, out RoleDetailVm response)
    {
        response = null!;
        var msg = _uow.Roles.GetByIdWithFunctions(request.RoleId, out var role);
        if (msg.Length > 0) return msg;

        msg = _uow.Functions.GetAllCategories(out var categories);
        if (msg.Length > 0) return msg;

        msg = _uow.Functions.GetAll(out var functions);
        if (msg.Length > 0) return msg;

        msg = _uow.Functions.GetRoleFunctions(request.RoleId, out var roleFunctions);
        if (msg.Length > 0) return msg;

        var roleFunctionSet = roleFunctions.Select(function => function.Id).ToHashSet();

        var categoryFunctionMap = new Dictionary<int, List<FunctionDetailVm>>();
        foreach (var function in functions)
        {
            var functionDetail = new FunctionDetailVm(
                function.Id,
                function.ApiUrl,
                function.Description,
                function.ButtonShow,
                function.Order,
                roleFunctionSet.Contains(function.Id));

            if (categoryFunctionMap.TryGetValue(function.CategoryId, out var categoryFunction))
            {
                categoryFunction.Add(functionDetail);
            }
            else
            {
                categoryFunctionMap[function.CategoryId] = [functionDetail];
            }
        }

        var functionCategories = new List<FunctionCategoryDetailVm>(categories.Count);
        foreach (var category in categories)
        {
            functionCategories.Add(new FunctionCategoryDetailVm(
                category.Id,
                category.Description,
                category.Identity,
                categoryFunctionMap.GetValueOrDefault(category.Id, [])
            ));
        }

        response = new RoleDetailVm(
            role?.EntityId,
            role?.Name,
            role?.Description,
            role?.Type,
            role?.Status,
            role?.IsDeleted,
            functionCategories
        );
        return string.Empty;
    }

    private string CheckPermission(string userId, out Dictionary<string, bool> buttonShow)
    {
        buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                HasFunction(userId, Category.Role, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0
                && isVisitTab
            },
            {
                ButtonShow.IsDetail,
                HasFunction(userId, Category.Role, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0
                && isDetail
            },
            {
                ButtonShow.IsCreate,
                HasFunction(userId, Category.Role, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0
                && isCreate
            },
            {
                ButtonShow.IsUpdate,
                HasFunction(userId, Category.Role, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0
                && isUpdate
            },
            {
                ButtonShow.IsDelete,
                HasFunction(userId, Category.Role, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0
                && isDelete
            }
        };
        return string.Empty;
    }

    public string HasFunction(string userId, int categoryId, string type, out bool hasFunction)
    {
        hasFunction = false;
        var msg = _uow.Functions.GetUserFunctions(userId, out var userFunctions);
        if (msg.Length > 0) return msg;

        hasFunction = userFunctions.Any(f => f.CategoryId == categoryId && f.ButtonShow == type);
        return string.Empty;
    }


    public async Task<ErrorOr<List<UserRole>>> GetRolesByUserId(string v)
    {
        var result = await DBMA.GetListAsync<UserRole>("usp_UserRole_GetRolesByUserId", new { UserId = v });
        if (result.IsError) return result.Errors;
        return result.Value!;
    }

    public Task<bool> IsInRoleAsync(object value, string v)
    {
        throw new NotImplementedException();

    }
}
