using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using STM.Api.Extensions;
using STM.Api.Hubs;
using STM.Application.Common.Constant; 
using STM.Application.Contracts.Notification;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _svc;
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationController(INotificationService svc, IHubContext<NotificationHub> hub)
    {
        _svc = svc;
        _hub = hub;
    }

    [HttpPost("test-all")]
    public async Task<IActionResult> TestAll([FromServices] IHubContext<NotificationHub> hub)
    {
        await hub.Clients.All.SendAsync("notification:new", new
        {
            Title = "Ping ALL",
            At = DateTime.UtcNow
        });
        return Ok();
    }

    [HttpPost("test-customer")]
    public async Task<IActionResult> TestCustomer()
    {
        await _hub.Clients.Group("role:customer")
            .SendAsync("notification:new", new
            {
                Title = "Ưu đãi dành cho Customer",
                Message = "Giảm 20% hôm nay",
                At = DateTime.UtcNow
            });

        return Ok(new { ok = true });
    }

    /// <summary>
    /// Gửi thông báo (Promo/System) tới toàn bộ Customer
    /// </summary>
    [HttpPost("broadcast")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> BroadcastWithImageAsync(
    [FromForm] CreateAndBroadcastForm form,
    CancellationToken ct)
    {
        Stream? stream = null; string? fileName = null;
        if (form.Image is not null && form.Image.Length > 0)
        {
            stream = form.Image.OpenReadStream();
            fileName = form.Image.FileName;
        }

        var req = new CreateAndBroadcastRequest(
            Title: form.Title,
            Message: form.Message,
            ImageUrl: null,          
            LinkUrl: form.LinkUrl,
            TypeId: form.TypeId,
            Priority: form.Priority
        );

        var res = await _svc.CreateForBroadcastToCustomersAsync(req, stream, fileName, ct);
        return await res.MatchAsync(
            async payload =>
            {
                await _hub.Clients.Group("role:customer").SendAsync("notification:new", payload, ct);
                return "Đã tạo & gửi thông báo tới toàn bộ khách hàng".ToResultOk();
            },
            errors => Task.FromResult(errors.ToResultError())
        );
    }

    /// <summary>
    /// Lấy hộp thư đến (inbox) của user hiện tại
    /// </summary>
    [HttpGet("inbox")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> Inbox([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var res = await _svc.GetInboxAsync(new GetInboxRequest(pageNumber, pageSize));
        return res.Match(
            v => new { total = v.total, items = v.items }.ToResultOk(),
            e => e.ToResultError());
    }

    /// <summary>
    /// Đếm số thông báo chưa đọc của user hiện tại
    /// </summary>
    [HttpGet("unread-count")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> UnreadCount()
    {
        var res = await _svc.GetUnreadCountAsync();
        return res.Match(v => v.ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Đánh dấu đã đọc một thông báo trong hộp thư đến của user hiện tại
    /// </summary>
    [HttpPost("read")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> MarkRead(Guid notificationUserId)
    {
        var res = await _svc.MarkReadAsync(notificationUserId);
        return res.Match(_ => Result.ResultOk, e => e.ToResultError());
    }
}
