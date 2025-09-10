using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Role;
using STM.Application.Services;
using STM.Domain.Enums;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Policy = Policies.EndpointAccess)]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    /// <summary>
    /// Tạo role mới
    /// </summary>
    [HttpPost("create")]
    public Result CreateRole(CreateRoleRequest request, IValidator<CreateRoleRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _roleService.Create(request, out var newRole);
        return msg.Length > 0 ? msg.AsResultError() : new CreateRoleResponse(newRole.EntityId).ToResultOk();
    }

    /// <summary>
    /// Cập nhật thông tin role
    /// </summary>
    [HttpPut("update")]
    public Result UpdateRole(UpdateRoleRequest request, IValidator<UpdateRoleRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _roleService.Update(request);
        return msg.Length > 0 ? msg.AsResultError() : Result.ResultOk;
    }

    /// <summary>
    /// Xóa role
    /// </summary>
    [HttpDelete("delete")]
    public Result DeleteRole(DeleteRoleRequest request)
    {
        var msg = _roleService.Delete(request);
        return msg.Length > 0 ? msg.AsResultError() : Result.ResultOk;
    }

    /// <summary>
    /// Lấy danh sách role
    /// </summary>
    [HttpGet("getAll")]
    public Result GetAll(string? roleName, RoleStatus status, int currentPage = 1, int pageSize = 10)
    {
        var msg = _roleService.GetAll(new GetAllRoleRequest(roleName, status, currentPage, pageSize), out var roles);
        return msg.Length > 0 ? msg.AsResultError() : roles.ToResultOk();
    }

    /// <summary>
    /// Lấy combobox role
    /// </summary>
    [HttpGet("getComboBox")]
    [AllowAnonymous]
    public Result GetAllForComboBox()
    {
        var msg = _roleService.GetAll(out var roles);
        return msg.Length > 0 ? msg.AsResultError() : roles.ToResultOk();
    }

    /// <summary>
    /// Lây thông tin role và các chức năng của role
    /// </summary>
    [HttpGet("getDetail")]
    public Result GetDetail([FromQuery] GetRoleDetailRequest request)
    {
        var msg = _roleService.GetDetail(request, out var roleDetail);
        return msg.Length > 0 ? msg.AsResultError() : roleDetail.ToResultOk();
    }
}
