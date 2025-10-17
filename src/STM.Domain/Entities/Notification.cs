using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;

public sealed class Notification : AuditableEntity<Guid>
{
    public Notification()
    {
        Id = Guid.CreateVersion7();
    }
    public string? Title { get; set; }
    public string Message { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public string? LinkUrl { get; set; }
    public int TypeId { get; set; }         
    public int Priority { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? SentAt { get; set; }
    public string? TargetUserId { get; set; } 
    public bool IsDeleted { get; set; }
}

public sealed class NotificationVm
{
    public Guid NotificationUserId { get; init; }
    public Guid NotificationId { get; init; }
    public string? Title { get; init; }
    public string Message { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public string? LinkUrl { get; init; }
    public int TypeId { get; init; }
    public int Priority { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}
