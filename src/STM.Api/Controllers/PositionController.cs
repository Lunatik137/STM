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
    //[Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> GetListAsync(int pageNumber = 1, int pageSize = 10, string? searchText = null)
    {
        return (await _positionService.GetAll(new GetAllPositionRequest(pageNumber, pageSize, searchText))).ToResult();
    }

    [HttpGet("getDetail")]
    //[Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> GetDetail(Guid id)
    {
        var result = await _positionService.GetDetail(new GetPositionDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }

    [HttpGet("getComboBox")]
    [AllowAnonymous]
    public async Task<Result> GetComboBoxAsync()
    {
        return (await _positionService.GetCombobox()).ToResult();
    }

    [HttpPost("create")]
    //[Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> CreateAsync([FromBody] CreatePositionRequest request)
    {
        var result = await _positionService.Create(request);
        return result.Match(
            value => "Tạo vị trí thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    [HttpPut("update")]
    //[Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> UpdateAsync([FromBody] UpdatePositionRequest request)
    {
        var result = await _positionService.Update(request);
        return result.Match(
            value => "Cập nhật vị trí thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    [HttpDelete("delete")]
    //[Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var result = await _positionService.Delete(id);
        return result.Match(
            value => "Xoá vị trí thành công".ToResultOk(),
            errors => errors.ToResultError());
    }
}
