using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Brand;
using STM.Application.Services;

[ApiController]
[Route("api/brands")]
public class BrandController : ControllerBase
{
    private readonly IBrandService _svc;
    public BrandController(IBrandService svc) { _svc = svc; }

    /// <summary>
    /// Lấy danh sách thương hiệu
    /// </summary>
    [HttpGet("getList")]
    public async Task<Result> GetListAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? searchText = null,
        bool? isActive = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var res = await _svc.GetAll(new GetAllBrandRequest(pageNumber, pageSize, searchText, isActive, fromDate, toDate));
        return res.ToResult();
    }

    /// <summary>
    /// Lấy chi tiết thương hiệu
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetDetailAsync(Guid id)
    {
        var res = await _svc.GetDetail(new GetBrandDetailRequest(id));
        return res.Match(x => x.ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Tạo mới thương hiệu
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> CreateAsync([FromForm] CreateBrandForm form, CancellationToken ct)
    {
        if (form.Logo is null || form.Logo.Length == 0)
            return "Logo bắt buộc".ToResultError();

        using var stream = form.Logo.OpenReadStream();
        var create = new CreateBrandRequest(form.Name, form.Description, form.IsActive);
        var res = await _svc.Create(create, stream, form.Logo.FileName, ct);
        return res.Match(_ => "Tạo thương hiệu thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Cập nhật thương hiệu
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> UpdateAsync([FromForm] UpdateBrandForm form, CancellationToken ct)
    {
        Stream? stream = null; string? fileName = null;
        if (form.Logo is not null && form.Logo.Length > 0)
        {
            stream = form.Logo.OpenReadStream();
            fileName = form.Logo.FileName;
        }
        var req = new UpdateBrandRequest(form.Id, form.Name, form.Description, form.IsActive);
        var res = await _svc.Update(req, stream, fileName, ct);
        return res.Match(_ => "Cập nhật thương hiệu thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Xóa thương hiệu
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var res = await _svc.Delete(id);
        return res.Match(_ => "Xóa thương hiệu thành công".ToResultOk(), e => e.ToResultError());
    }
}
