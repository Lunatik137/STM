using STM.Application.Common.Interfaces;
using System.Security.Claims;

namespace STM.Api.Infrastructure;

public class CurrentToken(IHttpContextAccessor httpContextAccessor) : IToken
{
    public string? Id => httpContextAccessor.HttpContext?.User.FindFirstValue("jti");

    public string? Expire => httpContextAccessor.HttpContext?.User.FindFirstValue("exp");
}