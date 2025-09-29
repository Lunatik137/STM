using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;      
using STM.Application.Contracts.Banner;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/banners")]
public class BannerController : ControllerBase
{
    private readonly IBannerService _service;

    public BannerController(IBannerService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lấy danh sách banner cho admin
    /// </summary>
    [HttpGet("getList")]
    public async Task<Result> GetListAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? searchText = null,
        bool? isActive = null)
    {
        var res = await _service.GetAll(new GetAllBannerRequest(pageNumber, pageSize, searchText, isActive));
        return res.ToResult();
    }

    /// <summary>
    /// Lấy chi tiết banner
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetDetailAsync(Guid id)
    {
        var res = await _service.GetDetail(new GetBannerDetailRequest(id));
        return res.Match(x => x.ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Tạo banner với ảnh bởi admin
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)] 
    public async Task<Result> CreateWithImageAsync([FromForm] CreateBannerForm form, CancellationToken ct)
    {
        if (form.Image is null || form.Image.Length == 0)
            return "Ảnh bắt buộc".ToResultError();

        var create = new CreateBannerRequest(
            form.Title, form.Description, form.LinkUrl,
            ImageUrl: "", form.Priority,
            StartAt: form.StartAt, EndAt: form.EndAt, IsActive: form.IsActive
        );

        using var stream = form.Image.OpenReadStream();
        var res = await _service.Create(create, stream, form.Image.FileName, ct);
        return res.Match(_ => "Tạo banner thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Cập nhật banner với ảnh bởi admin (nếu có)
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> UpdateWithImageAsync([FromForm] UpdateBannerForm form, CancellationToken ct)
    {
        Stream? stream = null; string? fileName = null;
        if (form.Image is not null && form.Image.Length > 0)
        {
            stream = form.Image.OpenReadStream();
            fileName = form.Image.FileName;
        }
        var updateReq = new UpdateBannerRequest(
            form.Id, form.Title, form.Description, form.LinkUrl, 
            ImageUrl: null, form.Priority,
            StartAt: form.StartAt, EndAt: form.EndAt, IsActive: form.IsActive
        );

        var res = await _service.Update(updateReq, stream, fileName, ct);
        return res.Match(_ => "Cập nhật banner thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Xóa banner bởi admin
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var res = await _service.Delete(id);
        return res.Match(_ => "Xóa banner thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Lấy danh sách banner đang hoạt động cho client
    /// </summary>
    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<Result> GetActiveAsync(int? limit = 10)
    {
        var res = await _service.GetActiveForClient(limit);
        return res.ToResult();
    }
}
