using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Notification;

public sealed record AdminListNotificationsRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchText = null,
    int? TypeId = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null,
    int Status = 0 // 0=all, 1=sent, 2=pending
);

public sealed record AdminNotificationVm(
    Guid Id,
    string? Title,
    string Message,
    string? ImageUrl,
    string? LinkUrl,
    int TypeId,
    int Priority,
    string? TargetUserId,
    DateTime? ScheduledAt,
    DateTime? SentAt,
    DateTime CreatedAtUtc,
    string? CreatedBy,
    DateTime? LastUpdatedAt,
    string? LastUpdatedBy
);

public sealed record ScheduleNotificationForm(
    string Title,
    string Message,
    string? LinkUrl,
    int TypeId,
    DateTime ScheduledAtUtc,
    int Priority = 0,
    string? UserId = null,
    IFormFile? Image = null
);

public sealed record ScheduleNotificationRequest(
    string Title,
    string Message,
    string? ImageUrl,
    string? LinkUrl,
    int TypeId,
    int Priority,
    DateTime ScheduledAtUtc,
    string? UserId
);

public sealed record GetSentByAdminRequest(
    DateTime? From,
    DateTime? To,
    int? TypeId,
    string? Search,
    int PageNumber = 1,
    int PageSize = 10);

public class AdminSentNotificationVm
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string Message { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public string? LinkUrl { get; set; }
    public int TypeId { get; set; }
    public int Priority { get; set; }

    public DateTime? ScheduledAt { get; set; }
    public DateTime? SentAt { get; set; }
    public Guid? TargetUserId { get; set; }   // nếu cột có thể null

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }     // DB là CHAR(36) -> string
    public DateTime? LastUpdatedAt { get; set; }
    public string? LastUpdatedBy { get; set; } // DB là CHAR(36) -> string
}
