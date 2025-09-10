using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.User;
using STM.Application.Services;
using STM.Domain.Enums;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Lấy danh sách người dùng
    /// </summary>
    [HttpGet("getList")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result GetList(
        Guid departmentId,
        string? textSearch,
        AccountStatus? status,
        int currentPage = 1,
        int pageSize = 10)
    {
        var query = new GetAllUserRequest(departmentId, textSearch, status, currentPage, pageSize);

        var msg = _userService.GetAll(query, out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    /// <summary>
    /// Lấy thông tin chi tiết người dùng
    /// </summary>
    [HttpGet("getDetail")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result GetDetail(Guid userId)
    {
        var msg = _userService.GetDetail(userId, out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpGet("getInfoByCitizenshipId")]
    public Result GetInfoByCitizenshipId(string citizenshipId)
    {
        var msg = _userService.GetInfoByCitizenshipId(
            new GetInfoByCitizenshipIdRequest(citizenshipId),
            out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    /// <summary>
    /// Thêm người dùng
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Create(CreateUserRequest request, IValidator<CreateUserRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _userService.Create(request, out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    /// <summary>
    /// Cập nhật người dùng
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Update(UpdateUserRequest request, IValidator<UpdateUserRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _userService.Update(request);
        return msg.Length > 0 ? msg.AsResultError() : "Cập nhật thành công".ToResultOk();
    }

    /// <summary>
    /// Đổi mật khẩu người dùng
    /// </summary>
    [HttpPut("changePassword")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result ChangePassword(ChangePasswordRequest request, IValidator<ChangePasswordRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) result.Errors.ToValidationErrorResult();

        var msg = _userService.ChangePassword(request);
        return msg.Length > 0 ? msg.AsResultError() : "Thay đổi mật khẩu thành công".ToResultOk();
    }

    /// <summary>
    /// Xoá người dùng
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Delete(Guid userId)
    {
        var msg = _userService.Delete(userId);
        return msg.Length > 0 ? msg.AsResultError() : "Xóa thành công".ToResultOk();
    }
}
