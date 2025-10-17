using STM.Application.Contracts.Notification;
using STM.Domain.Entities;

namespace STM.Application.Mappings;

public static class NotificationMappings
{
    public static NotificationBroadcastPayload ToBroadcastPayload(this Notification n)
        => new NotificationBroadcastPayload(
            NotificationId: n.Id,
            Title: n.Title,
            Message: n.Message,
            ImageUrl: n.ImageUrl,
            LinkUrl: n.LinkUrl,
            TypeId: n.TypeId,
            Priority: n.Priority,
            CreatedAtUtc: n.CreatedAt
        );
}
