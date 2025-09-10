using BSS;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/systemKey")]
public class SystemKeyController : ControllerBase
{
    private readonly ISystemKeyService _systemKeyService;

    public SystemKeyController(ISystemKeyService systemKeyService)
    {
        _systemKeyService = systemKeyService;
    }

    /// <summary>
    /// Lấy danh sách tất cả các system key
    /// </summary>
    [HttpGet("getAll")]
    public Result GetAllSystemKey()
    {
        var msg = _systemKeyService.GetAll(out var systemKeys);
        return msg.Length > 0 ? msg.AsResultError() : systemKeys.ToResultOk();
    }
}
