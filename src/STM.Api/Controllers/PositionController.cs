using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Position;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/positions")]
public class PositionController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    [HttpGet("getList")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result GetList(int pageNumber = 1, int pageSize = 10, string? searchText = null)
    {
        var msg = _positionService.GetAll(new GetAllPositionRequest(pageNumber, pageSize, searchText), out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpGet("getDetail")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result GetDetail(Guid id)
    {
        var request = new GetPositionDetailRequest(id);
        var msg = _positionService.GetDetail(request, out var response, out var buttonShow);
        return msg.Length > 0 ? msg.AsResultError() : new { Data = response, ButtonShow = buttonShow }.ToResultOk();
    }

    [HttpGet("getComboBox")]
    [AllowAnonymous]
    public Result GetComboBox()
    {
        var msg = _positionService.GetCombobox(out var positions);
        return msg.Length > 0 ? msg.AsResultError() : positions.ToResultOk();
    }

    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Create([FromBody] CreatePositionRequest request)
    {
        var msg = _positionService.Create(request);
        return msg.Length > 0 ? msg.AsResultError() : "Tạo vị trí thành công".ToResultOk();
    }

    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Update([FromBody] UpdatePositionRequest request)
    {
        var msg = _positionService.Update(request);
        return msg.Length > 0 ? msg.AsResultError() : "Cập nhật vị trí thành công".ToResultOk();
    }

    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public Result Delete(Guid id)
    {
        var msg = _positionService.Delete(id);
        return msg.Length > 0 ? msg.AsResultError() : "Xóa vị trí thành công".ToResultOk();
    }
}
