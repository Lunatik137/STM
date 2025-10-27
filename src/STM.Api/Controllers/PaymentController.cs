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

    /// <summary>
    /// Tạo đơn thanh toán MOMO (test)
    /// </summary>
    [HttpPost("momo/create")]
    public async Task<Result> Create([FromQuery] Guid orderId,[FromQuery] string desc)
    {
        var result = await _momoService.CreatePaymentAsync(orderId, desc);
        return result.Match(
           url => new { Success = true, PaymentUrl = url }.ToResultOk(),
           errors => errors.ToResultError()
       );
    }


    /// <summary>
    /// Xử lý IPN do MoMo gửi về (Server-to-Server)
    /// </summary>
    [HttpPost("momo/ipn")]
    public async Task<IActionResult> Ipn([FromBody] MomoIpnRequest data)
    {
        var result = await _momoService.HandleIpnAsync(data);
        return result.Match(
            _ => Ok(new { returnCode = 0, message = "IPN received" }),
            errors => Ok(new { returnCode = -1, message = errors.FirstOrDefault().Description ?? "IPN processing failed" })
        );
    }

    /// <summary>
    /// confirm thanh toán từ client sau khi người dùng hoàn tất thanh toán trên MoMo App
    /// </summary>
    [HttpPost("momo/confirm")]
    public async Task<IActionResult> MomoConfirm([FromQuery] string orderId, [FromQuery] long amount, [FromQuery] bool isSuccess)
    {
        var result = await _momoService.ConfirmPaymentAsync(orderId, amount, isSuccess);
        return result.Match(
            _ => Ok(new { }),
            errors => Ok(new { message = errors.FirstOrDefault().Description ?? "No confirm" })
        );
    }

    [HttpPost("momo/refund")]
    public async Task<IActionResult> Refund([FromQuery] Guid paymentTransactionId, [FromQuery] long amount, [FromQuery] string reason = "Hoàn tiền đơn hàng")
    {
        var result = await _momoService.RefundPaymentAsync(paymentTransactionId, amount, reason);
        return result.Match<IActionResult>(
            _ => Ok(new { success = true, message = "Refund request sent" }),
            errors => BadRequest(new { success = false, message = errors.FirstOrDefault().Description })
        );
    }


}

