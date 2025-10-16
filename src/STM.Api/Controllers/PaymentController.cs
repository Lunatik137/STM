using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Application.Contracts.Payment;
using STM.Application.Services.PaymentService;
using System.Security.Cryptography;
using System.Text;
using static Org.BouncyCastle.Math.EC.ECCurve;
using System.Text.Json;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController :ControllerBase
{
    private readonly IZaloPayService _zaloPayService;

    public PaymentController(IZaloPayService zaloPayService)
    {
        _zaloPayService = zaloPayService;
    }

    /// <summary>
    /// Tạo đơn thanh toán ZaloPay (test)
    /// </summary>
    [HttpPost("zalopay/create")]
    public async Task<IActionResult> CreatePayment([FromQuery] long amount, [FromQuery] string description = "Thanh toán đơn hàng")
    {
        var result = await _zaloPayService.CreatePaymentAsync(amount, description);
        if (result.isSuccess)
        {
            return Ok(new
            {
                Success = true,
                PaymentUrl = result.messageOrUrl
            });
        }

        return BadRequest(new
        {
            Success = false,
            Error = result.messageOrUrl
        });
    }

    /// <summary>
    /// Callback từ ZaloPay (sau khi người dùng thanh toán xong)
    /// </summary>
    [HttpPost("zalopay/callback")]
    public async Task<IActionResult> Callback([FromBody] JsonElement body)
    {
        string dataStr = body.GetProperty("data").GetString();
        string mac = body.GetProperty("mac").GetString();

        var result = await _zaloPayService.CallbackPaymentAsync(dataStr, mac);
        return Ok(new { return_code = result.returnCode, return_message = result.returnMessage });
    }
}

