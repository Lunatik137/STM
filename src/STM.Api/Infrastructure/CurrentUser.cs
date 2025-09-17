using STM.Application.Common.Interfaces;
using System.Security.Claims;

namespace STM.Api.Infrastructure;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
{
    public string? Id => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
