using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Contracts.Address;
using STM.Application.Services;

[ApiController]
[Route("api/addresses")]
[Authorize] 
public class AddressController : ControllerBase
{
    private readonly IAddressService _svc;
    public AddressController(IAddressService svc) => _svc = svc;

    /// <summary>
    /// Lấy danh sách địa chỉ của người dùng hiện tại
    /// </summary>
    [HttpGet("mine")]
    public async Task<Result> GetMine()
        => (await _svc.GetMineAsync()).ToResult();

    /// <summary>
    /// Lấy địa chỉ mặc định của người dùng hiện tại
    /// </summary>
    [HttpGet("mine/default")]
    public async Task<Result> GetMyDefault()
        => (await _svc.GetDefaultByCurrentUserAsync()).ToResult();

    /// <summary>
    /// Lấy chi tiết địa chỉ theo Id
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetById(Guid id)
        => (await _svc.GetByIdAsync(id)).ToResult();

    /// <summary>
    /// Tạo địa chỉ mới
    /// </summary>
    [HttpPost("create")]
    public async Task<Result> Create([FromBody] CreateAddressRequest req)
        => (await _svc.CreateAsync(req)).Match(_ => "Tạo địa chỉ thành công".ToResultOk(), e => e.ToResultError());

    /// <summary>
    /// Cập nhật địa chỉ
    /// </summary>
    [HttpPut("update")]
    public async Task<Result> Update([FromBody] UpdateAddressRequest req)
        => (await _svc.UpdateAsync(req)).Match(_ => "Cập nhật địa chỉ thành công".ToResultOk(), e => e.ToResultError());

    /// <summary>
    /// Xoá địa chỉ
    /// </summary>
    [HttpDelete("delete")]
    public async Task<Result> Delete(Guid id)
        => (await _svc.DeleteAsync(id)).Match(_ => "Xoá địa chỉ thành công".ToResultOk(), e => e.ToResultError());
}
