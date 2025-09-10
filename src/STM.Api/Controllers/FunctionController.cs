using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/functions")]
[Authorize]
public class FunctionController : ControllerBase
{
    private readonly IFunctionService _functionService;

    public FunctionController(IFunctionService functionService)
    {
        _functionService = functionService;
    }

    /// <summary>
    /// Lấy danh sách chức năng
    /// </summary>
    [HttpGet("getAll")]
    public Result GetAll()
    {
        var msg = _functionService.GetAll(out var functions);
        return msg.Length > 0 ? msg.AsResultError() : functions.ToResultOk();
    }
}
