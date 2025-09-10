using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace STM.Api.Infrastructure;

public class CustomAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsJsonAsync(new Result
            {
                Status = 1,
                StatusCode = StatusCodes.Status403Forbidden,
                Object = "Người dùng không có quyền truy cập chức năng này"
            });
        }
        else if (authorizeResult.Challenged)
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsJsonAsync(new Result
            {
                Status = 1,
                StatusCode = StatusCodes.Status401Unauthorized,
                Object = "Người dùng chưa được xác thực"
            });
        }
        else
        {
            await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
        }
    }
}