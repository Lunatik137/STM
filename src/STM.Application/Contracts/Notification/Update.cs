using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Notification;

public sealed record UpdateNotificationRequest(
    string? Title,
    string Message,
    string? ImageUrl,
    string? LinkUrl,
    int TypeId,
    int? Priority
);

public sealed record UpdateNotificationForm(
    Guid Id,               
    string Title,
    string Message,
    string? LinkUrl,
    int TypeId,
    int Priority = 0,
    IFormFile? Image = null
);
