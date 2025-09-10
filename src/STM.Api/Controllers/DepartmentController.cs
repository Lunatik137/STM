using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Department;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize(Policy = Policies.EndpointAccess)]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    /// <summary>
    /// Lấy danh sách phòng ban
    /// </summary>
    [HttpGet("getList")]
    public Result GetAll()
    {
        var msg = _departmentService.GetAll(out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpGet("getAllForCombobox")]
    [AllowAnonymous]
    public Result GetAllForCombobox()
    {
        var msg = _departmentService.GetAllForComboBox(out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    /// <summary>
    /// Tạo mới phòng ban
    /// </summary>
    [HttpPost("insert")]
    public Result Create(UpsertDepartmentRequest request, IValidator<UpsertDepartmentRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _departmentService.Upsert(request, out var response);
        return msg.Length > 0
            ? msg.AsResultError()
            : response.ToResultOk();
    }

    /// <summary>
    /// Cập nhật phòng ban
    /// </summary>
    [HttpPut("update")]
    public Result Update(UpsertDepartmentRequest request, IValidator<UpsertDepartmentRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _departmentService.Upsert(request, out _);
        return msg.Length > 0 ? msg.AsResultError() : "Sửa phòng ban thành công".ToResultOk();
    }

    /// <summary>
    /// Xóa phòng ban
    /// </summary>
    [HttpDelete("delete")]
    public Result Delete([FromQuery] Guid departmentId)
    {
        var msg = _departmentService.Delete(departmentId);
        return msg.Length > 0 ? msg.AsResultError() : "Xóa phòng ban thành công".ToResultOk();
    }
}
