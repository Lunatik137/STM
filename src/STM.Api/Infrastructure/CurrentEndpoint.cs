using STM.Application.Common.Interfaces;

namespace STM.Api.Infrastructure;

public class CurrentEndpoint(IHttpContextAccessor httpContextAccessor) : IEndpoint
{
    public string Path => httpContextAccessor.HttpContext?.Request.Path.Value ?? string.Empty;
}