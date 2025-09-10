using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Contracts.Identity;
using STM.Application.Services;
using System.Security.Claims;
using Log = Serilog.Log;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/identity")]
public class IdentityController : ControllerBase
{
    private readonly IIdentityService _identityService;
    private readonly IOtpService _otpService;

    public IdentityController(IIdentityService identityService, IOtpService otpService)
    {
        _identityService = identityService;
        _otpService = otpService;
    }

    [HttpPost("register")]
    public Result Register(RegisterRequest request, [FromServices] IValidator<RegisterRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _identityService.Register(request, out var userId);
        return msg.Length > 0 ? msg.AsResultError() : new { Id = userId }.ToResultOk();
    }

    [HttpPost("login")]
    public Result Login(LoginRequest request)
    {
        var msg = _identityService.Login(request, out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpGet("google-login")]
    public async Task GoogleLogin(string? returnUrl = null)
    {
        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var redirectUri =
            $"{baseUrl}/api/identity/google-response?returnUrl={Uri.EscapeDataString(returnUrl ?? string.Empty)}";

        await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme, new AuthenticationProperties
        {
            RedirectUri = redirectUri
        });
    }

    [HttpGet("google-response")]
    public async Task<IActionResult> GoogleResponse(string? returnUrl)
    {
        var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        if (!result.Succeeded) return Unauthorized();

        var externalEmail = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
        var externalFullName = result.Principal.FindFirst(ClaimTypes.Name)?.Value;

        var msg = _identityService.ExternalLogin(
            new ExternalLoginRequest(externalEmail, externalFullName),
            out var response);
        if (msg.Length > 0)
        {
            Log.Error("External login failed: {Message}", msg);
            BSS.Log.WriteErrorLog(msg);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        var redirectWithToken =
            $"{returnUrl?.Trim('/')}#access_token={response.AccessToken}&refresh_token={response.RefreshToken}&user_detail_required={response.IsUserDetailRequired}";

        return Redirect(redirectWithToken);
    }

    [HttpPost("refreshToken")]
    public Result Refresh(RefreshTokenRequest request)
    {
        var msg = _identityService.Refresh(request, out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpPost("logout")]
    [Authorize]
    public Result Logout()
    {
        var msg = _identityService.Logout();
        return msg.Length > 0 ? msg.AsResultError() : Result.ResultOk;
    }

    [HttpPut("changePassword")]
    [Authorize]
    public Result ChangePassword(
        ChangePasswordRequest request,
        [FromServices] IValidator<ChangePasswordRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = _identityService.ChangePassword(request);
        return msg.Length > 0 ? msg.AsResultError() : Result.ResultOk;
    }

    [HttpGet("getInfo")]
    [Authorize]
    public Result GetUserInfo()
    {
        var msg = _identityService.GetUserInfo(out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpGet("getTabs")]
    [Authorize]
    public Result GetTabs()
    {
        var msg = _identityService.GetTabs(out var response);
        return msg.Length > 0 ? msg.AsResultError() : response.ToResultOk();
    }

    [HttpPost("sendOtp")]
    public Result SendOtp(string email)
    {
        var msg = _otpService.SendOtp(email);
        return msg.Length > 0 ? msg.AsResultError() : "Gửi mã OTP thành công".ToResultOk();
    }

    [HttpPost("forgotPassword")]
    public Result ForgotPassword(
        ForgotPasswordRequest request,
        [FromServices] IValidator<ForgotPasswordRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();
        var msg = _identityService.ForgotPassword(request);
        return msg.Length > 0 ? msg.AsResultError() : "Đổi mật khẩu thành công".ToResultOk();
    }
}
