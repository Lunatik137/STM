using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using STM.Api.Extensions;
using STM.Api.Notifications;
using STM.Application.Common.Constant; 
using STM.Application.Contracts.Notification;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _svc;
    private readonly INotificationPusher _pusher;

    public NotificationController(
        INotificationService svc,
        INotificationPusher pusher)
    {
        _svc = svc;
        _pusher = pusher;
    }

    [HttpPost("test-all")]
    public async Task<IActionResult> TestAll()
    {
        await _pusher.PushAllAsync(new { title = "Ping ALL", at = DateTime.UtcNow });
        return Ok();
    }

    [HttpPost("test-customer")]
    public async Task<IActionResult> TestCustomer()
    {
        await _pusher.PushRoleAsync("Customer", new
        {
            title = "Ưu đãi dành cho Customer",
            message = "Giảm 20% hôm nay",
            at = DateTime.UtcNow
        });
        return Ok();
    }

    /// <summary>
    /// Tạo notification (promo/system) và broadcast tới toàn bộ Customer.
    /// Admin (HTTP) thấy payload trong response; Customer (WS) nhận realtime.
    /// </summary>
    [HttpPost("broadcast")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> ScheduleWithImageAsync([FromForm] CreateAndBroadcastForm form, CancellationToken ct)
    {
        Stream? stream = null; string? fileName = null;
        DateTime? scheduledAt = form.ScheduledAt is not null && form.ScheduledAt > DateTime.UtcNow
            ? form.ScheduledAt : null;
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
            Priority: form.Priority,
            UserId: string.IsNullOrWhiteSpace(form.UserId) ? null : form.UserId,
            ScheduledAt: scheduledAt 
        );

        var res = await _svc.CreateForBroadcastToCustomersAsync(req, stream, fileName, ct);
        return await res.MatchAsync(
            async payload =>
            {
                return new
                {
                    message = scheduledAt is null ? "Đã gửi ngay" : $"Đã lên lịch gửi lúc {scheduledAt:O}",
                    payload
                }.ToResultOk();
            },
            e => Task.FromResult(e.ToResultError())
        );
    }


    /// <summary>
    /// Lấy hộp thư đến (inbox) của user hiện tại
    /// </summary>
    [HttpGet("inbox")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> Inbox([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] int? typeId = null)
    {
        var res = await _svc.GetInboxAsync(new GetInboxRequest(pageNumber, pageSize, typeId));
        return res.Match(v => new { total = v.total, items = v.items }.ToResultOk(), e => e.ToResultError());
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

    /// <summary>
    /// Cập nhật thông báo (chỉ Admin)
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    [RequestSizeLimit(20_000_000)]
    public async Task<Result> UpdateWithImageAsync([FromForm] UpdateNotificationForm form, CancellationToken ct)
    {
        Stream? stream = null; string? fileName = null;

        if (form.Image is not null && form.Image.Length > 0)
        {
            stream = form.Image.OpenReadStream();
            fileName = form.Image.FileName;
        }

        var req = new UpdateNotificationRequest(
            form.Title,
            form.Message,
            ImageUrl:null,      
            form.LinkUrl,
            form.TypeId,
            form.Priority
        );

        var res = await _svc.UpdateAsync(form.Id, req, stream, fileName, ct);
        return res.Match(
            _ => "Cập nhật thông báo thành công".ToResultOk(),
            e => e.ToResultError());
    }

    /// <summary>
    /// Xóa thông báo (chỉ Admin)
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> Delete(Guid id)
    {
        var res = await _svc.DeleteAsync(id);
        return res.Match(
            _ => "Xóa thông báo thành công".ToResultOk(),
            e => e.ToResultError());
    }

    /// <summary>
    /// Lấy danh sách thông báo đã gửi bởi Admin (chỉ Admin)
    /// </summary>
    [HttpGet("sent")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> Sent(
    [FromQuery] DateTime? from = null,
    [FromQuery] DateTime? to = null,
    [FromQuery] int? typeId = null,
    [FromQuery] string? search = null,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var res = await _svc.GetSentByAdminAsync(new GetSentByAdminRequest(
            From: from, To: to, TypeId: typeId, Search: search,
            PageNumber: pageNumber, PageSize: pageSize));

        return res.Match(
            v => new { total = v.total, items = v.items }.ToResultOk(),
            e => e.ToResultError());
    }

}
