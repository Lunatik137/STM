using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Order;
using STM.Application.Services;

namespace STM.Api.Controllers;
[ApiController]
[Route("api")]
[Authorize(Policy = Policies.EndpointAccess)]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }


    /// <summary>
    /// Lấy danh sách đơn hàng khách hàng
    /// </summary>
    [HttpGet("buyer/orders")]
    public async Task<Result> GetBuyerOrders([FromQuery] GetAllOrderRequest request)
    {
        return (await _orderService.GetAllBuyerOrdersAsync(request)).ToResult();
    }

    /// <summary>
    /// Lấy danh sách đơn hàng seller
    /// </summary>
    [HttpGet("seller/orders")]
    public async Task<Result> GetSellerOrders([FromQuery] GetAllOrderRequest request)
    {
        return (await _orderService.GetAllSellerOrdersAsync(request)).ToResult();
    }

    /// <summary>
    /// Lấy danh sách đơn hàng admin
    /// </summary>
    [HttpGet("admin/orders")]
    public async Task<Result> GetAdminOrders([FromQuery] GetAllOrderRequest request)
    {
        return (await _orderService.GetAllAdminOrdersAsync(request)).ToResult();
    }

    /// <summary>
    /// Lấy chi tiết đơn hàng customer
    /// </summary>
    [HttpGet("buyer/order/etail/")]
    public async Task<Result> GetBuyerOrderDetailAsync([FromQuery] Guid id)
    {
        var result = await _orderService.GetBuyerOrderDetailAsync(new GetOrderDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Lấy chi tiết đơn hàng seller
    /// </summary>
    [HttpGet("seller/order/detail")]
    public async Task<Result> GetSellerOrderDetailAsync([FromQuery] Guid id)
    {
        var result = await _orderService.GetSellerOrderDetailAsync(new GetOrderDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }
    /// <summary>
    /// Lấy chi tiết đơn hàng admin
    /// </summary>
    [HttpGet("admin/order/detail")]
    public async Task<Result> GetAdminOrderDetailAsync([FromQuery] Guid id)
    {
        var result = await _orderService.GetAdminOrderDetailAsync(new GetOrderDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }

    ///// <summary>
    ///// Tạo đơn hàng mới
    ///// </summary>
    //[HttpPost("create")]
    //public async Task<Result> CreateAsync([FromBody] CreateOrderRequest request)
    //{
    //    var result = await _orderService.CreateAsync(request);
    //    return result.Match(
    //        orderId => new { OrderId = orderId }.ToResultOk(),
    //        errors => errors.ToResultError());
    //}

    ///// <summary>
    ///// Cập nhật trạng thái đơn hàng
    ///// </summary>
    //[HttpPut("updateStatus")]
    //public async Task<Result> UpdateStatusAsync([FromBody] UpdateOrderStatusRequest request)
    //{
    //    var result = await _orderService.UpdateStatusAsync(request);
    //    return result.Match(
    //        value => "Cập nhật trạng thái thành công".ToResultOk(),
    //        errors => errors.ToResultError());
    //}

    ///// <summary>
    ///// Cập nhật trạng thái thanh toán
    ///// </summary>
    //[HttpPut("updatePaymentStatus")]
    //public async Task<Result> UpdatePaymentStatusAsync([FromBody] UpdatePaymentStatusRequest request)
    //{
    //    var result = await _orderService.UpdatePaymentStatusAsync(request);
    //    return result.Match(
    //        value => "Cập nhật trạng thái thanh toán thành công".ToResultOk(),
    //        errors => errors.ToResultError());
    //}

    ///// <summary>
    ///// Cập nhật thông tin vận chuyển
    ///// </summary>
    //[HttpPut("updateShipping")]
    //public async Task<Result> UpdateShippingAsync([FromBody] UpdateShippingInfoRequest request)
    //{
    //    var result = await _orderService.UpdateShippingInfoAsync(request);
    //    return result.Match(
    //        value => "Cập nhật thông tin vận chuyển thành công".ToResultOk(),
    //        errors => errors.ToResultError());
    //}

    ///// <summary>
    ///// Hủy đơn hàng
    ///// </summary>
    //[HttpPost("cancel")]
    //public async Task<Result> CancelAsync([FromBody] CancelOrderRequest request)
    //{
    //    var result = await _orderService.CancelAsync(request);
    //    return result.Match(
    //        value => "Hủy đơn hàng thành công".ToResultOk(),
    //        errors => errors.ToResultError());
    //}




}
