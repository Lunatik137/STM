using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Notification;

public sealed record CreateAndBroadcastRequest(
    string? Title,
    string Message,
    string? ImageUrl,
    string? LinkUrl,
    int TypeId,
    int? Priority,
    string? UserId,            
    DateTime? ScheduledAt     
);

public sealed record CreateAndBroadcastForm(
    string Title,
    string Message,
    string? LinkUrl,
    int TypeId,
    int Priority = 0,
    IFormFile? Image = null,
    string? UserId = null,
    DateTime? ScheduledAt = null 
);

public sealed record GetInboxRequest(int PageNumber = 1, int PageSize = 10, int? TypeId = null);


public sealed record NotificationBroadcastPayload(
    Guid NotificationId,
    string? Title,
    string Message,
    string? ImageUrl,
    string? LinkUrl,
    int TypeId,
    int Priority,
    DateTime CreatedAtUtc
);
