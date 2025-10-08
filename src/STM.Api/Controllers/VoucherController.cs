using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Voucher;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VoucherController : ControllerBase
{
    private readonly IVoucherService _svc;
    public VoucherController(IVoucherService svc) { _svc = svc; }

    /// <summary>
    /// Lấy danh sách voucher
    /// </summary>
    [HttpGet("getList")]
    public async Task<Result> GetListAsync(
        [FromServices] IValidator<GetAllVoucherRequest> validator,
        CancellationToken ct,
        string? ownerType, string? shopId, int pageNumber = 1, int pageSize = 10, string? searchText = null, string? status = "ALL", string? voucherType = null)
    {
        var req = new GetAllVoucherRequest(pageNumber, pageSize, searchText, ownerType, shopId, status, voucherType);
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        return (await _svc.GetAll(req)).ToResult();
    }

    /// <summary>
    /// Lấy chi tiết voucher
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetDetail(Guid id)
    {
        var result = await _svc.GetDetail(new GetVoucherDetailRequest(id));
        return result.Match(
            v => new { Data = v.Item1, ButtonShow = v.Item2 }.ToResultOk(),
            e => e.ToResultError());
    }

    /// <summary>
    /// Tạo voucher
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> CreateAsync(
        [FromBody] CreateVoucherRequest request,
        [FromServices] IValidator<CreateVoucherRequest> validator,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(request, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.Create(request);
        return res.Match(_ => "Tạo voucher thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Cập nhật voucher
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> UpdateAsync(
        [FromBody] UpdateVoucherRequest request,
        [FromServices] IValidator<UpdateVoucherRequest> validator,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(request, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.Update(request, ct);
        return res.Match(_ => "Cập nhật voucher thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Xóa voucher
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var res = await _svc.Delete(id);
        return res.Match(_ => "Xóa voucher thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Nhận voucher (ví voucher)
    /// </summary>
    [HttpPost("claim")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> ClaimAsync(Guid voucherId)
    {
        var res = await _svc.Claim(voucherId);
        return res.Match(_ => "Lưu voucher thành công".ToResultOk(),
                         e => e.ToResultError());
    }

    /// <summary>
    /// Áp dụng voucher
    /// </summary>
    [HttpPost("apply")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> ApplyAsync([FromQuery] Guid? voucherId, [FromQuery] string? code,
                                     [FromQuery] Guid? shopId, [FromQuery] decimal orderAmount,
                                     [FromQuery] decimal eligibleAmount)
    {
        var res = await _svc.Apply(voucherId, code, shopId, orderAmount, eligibleAmount);
        return res.Match(v => new { VoucherId = v.voucherId, VoucherType = v.voucherType, Discount = v.discount }.ToResultOk(),
                         e => e.ToResultError());
    }

    /// <summary>
    /// Xác nhận dùng voucher (dành cho ví voucher)
    /// </summary>
    [HttpPost("confirm-usage")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> ConfirmUsageAsync(Guid voucherId)
    {
        var res = await _svc.ConfirmUsage(voucherId);
        return res.Match(_ => "Xác nhận dùng voucher OK".ToResultOk(),
                         e => e.ToResultError());

    }

    /// <summary>
    /// Áp dụng nhiều voucher
    /// </summary>
    [HttpPost("apply-many")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> ApplyManyAsync([FromBody] ApplyManyReq req)
    {
        var res = await _svc.ApplyMany(
            req.ShopId, req.OrderAmount, req.ItemsEligible, req.ShippingEligible,
            req.ShopCode, req.SystemCode, req.ShippingCode);

        return res.Match(v => new
        {
            Shop = v.Shop,
            System = v.System,
            Shipping = v.Shipping,
            TotalDiscount = v.TotalDiscount
        }.ToResultOk(),
                e => e.ToResultError());
    }
}
