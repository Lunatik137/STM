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
    int Status = 0 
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
    DateTime CreatedAtUtc,
    string? CreatedBy,
    DateTime? LastUpdatedAt,
    string? LastUpdatedBy
);

public sealed record GetSentByAdminRequest(
    int? TypeId,
    string? Search,
    int PageNumber = 1,
    int PageSize = 10,
    DateTime? From = null,
    DateTime? To = null
    );

public class AdminSentNotificationVm
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string Message { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public string? LinkUrl { get; set; }
    public int TypeId { get; set; }
    public int Priority { get; set; }

    public Guid? TargetUserId { get; set; }   

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }    
    public DateTime? LastUpdatedAt { get; set; }
    public string? LastUpdatedBy { get; set; } 
}
