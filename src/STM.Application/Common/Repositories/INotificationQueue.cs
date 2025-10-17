using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories;

public interface INotificationQueue
{
    Task PublishAsync(Guid notificationId, DateTime? scheduledAtUtc, string createdBy, string? targetUserId);
}

