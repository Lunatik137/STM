using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Contracts.Payment;
using STM.Application.Services.PaymentService;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IZaloPayService _zaloPayService;
    private readonly IMomoService _momoService;

    public PaymentController(IZaloPayService zaloPayService, IMomoService momoService)
    {
        _zaloPayService = zaloPayService;
        _momoService = momoService; 
    }

    /// <summary>
    /// Tạo đơn thanh toán ZaloPay (test)
    /// </summary>
    [HttpPost("zalopay/create")]
    public async Task<Result> CreatePaymentWithZaloPay([FromBody] CreatePaymentRequest request)
    {
        var result = await _zaloPayService.CreatePaymentAsync(request.OrderId);
        return result.Match(
            url => new { Success = true, PaymentUrl = url }.ToResultOk(),
            errors => errors.ToResultError()
        );
    }

    /// <summary>
    /// Callback từ ZaloPay (sau khi người dùng thanh toán xong)
    /// </summary>
    [HttpPost("zalopay/callback")]
    public async Task<IActionResult> CallbackWithZaloPay([FromBody] JsonElement body)
    {
        string dataStr = body.GetProperty("data").GetString();
        string mac = body.GetProperty("mac").GetString();

        var result = await _zaloPayService.CallbackPaymentAsync(dataStr, mac);
        return result.Match(
            _ => Ok(new { return_code = 1, return_message = "OK" }),
            errors => Ok(new { return_code = -1, return_message = errors.FirstOrDefault().Description ?? "FAIL" })
        );
    }

    /// <summary>
    /// Tạo đơn Refund ZaloPay (test)
    /// </summary>
    [HttpPost("zalopay/createRefund")]
    public async Task<Result> RefundPaymentWithZaloPay([FromBody] RefundPaymentRequest request)
    {
        var result = await _zaloPayService.RefundAsync(request.PaymentTransactionId, request.Description);
        return result.Match(
           value => "Gửi refund thành công".ToResultOk(),
           errors => errors.ToResultError());
    }

    ///// <summary>
    ///// Tạo đơn thanh toán Momo (test)
    ///// </summary>
    //[HttpPost("momo/create")]
    //public async Task<Result> CreatePaymentWithMoMo([FromBody] CreatePaymentRequest request)
    //{
    //    var result = await _zaloPayService.CreatePaymentAsync(request.OrderId, request.Amount, request.Description);
    //    return result.Match(
    //        url => new { Success = true, PaymentUrl = url }.ToResultOk(),
    //        errors => errors.ToResultError()
    //    );
    //}

}

