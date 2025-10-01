using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories
{
    public interface INotificationRepository
    {
        Task CreateAsync(Notification n);
        Task BroadcastToCustomersAsync(Guid notificationId, string customerRoleId);
        Task<ErrorOr<List<NotificationVm>>> GetInboxAsync(string userId, int page, int size);
        Task<ErrorOr<int>> GetUnreadCountAsync(string userId);
        Task MarkReadAsync(Guid notificationUserId, string userId);
        Task<List<string>> GetAllCustomerUserIdsAsync();
    }
}
