using Microsoft.AspNetCore.Authorization;
using STM.Application.Common.Repositories;
using System.Security.Claims;

namespace STM.Api.Infrastructure;

public class EndpointAccessRequirement : IAuthorizationRequirement;

public class EndpointAccessHandler : AuthorizationHandler<EndpointAccessRequirement>
{
    private readonly IFunctionRepository _functionRepository;

    public EndpointAccessHandler(IServiceScopeFactory factory)
    {
        using var scope = factory.CreateScope();
        _functionRepository = scope.ServiceProvider.GetRequiredService<IFunctionRepository>();
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        EndpointAccessRequirement requirement)
    {
        var httpContext = context.Resource as HttpContext ?? throw new InvalidOperationException();

        // Bypass nếu là dev token
        var tokenJti = httpContext.User.FindFirstValue("jti");
        if (tokenJti == "dev-token")
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            context.Fail();
            return Task.CompletedTask;
        }

        var msg = _functionRepository.GetAll(out var allowedEndpoints);
        if (msg.Length > 0)
        {
            context.Fail();
            return Task.CompletedTask;
        }

        msg = _functionRepository.GetUserFunctions(userId, out var userAllowedEndpoints);
        if (msg.Length > 0)
        {
            context.Fail();
            return Task.CompletedTask;
        }

        var path = httpContext.Request.Path.Value;
        if (path is null)
        {
            context.Fail();
            return Task.CompletedTask;
        }

        if (allowedEndpoints
                .Select(x => x.ApiUrl)
                .Contains(httpContext.Request.Path.Value, StringComparer.OrdinalIgnoreCase)
            && userAllowedEndpoints
                .Select(x => x.ApiUrl)
                .Contains(httpContext.Request.Path.Value, StringComparer.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }

        return Task.CompletedTask;
    }
}