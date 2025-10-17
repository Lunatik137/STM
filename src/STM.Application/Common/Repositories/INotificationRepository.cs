using ErrorOr;
using STM.Application.Contracts.Notification;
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
        Task<ErrorOr<Notification?>> GetByIdAsync(Guid id);
        Task<ErrorOr<List<AdminSentNotificationVm>>> GetSentByAdminAsync(
            string createdBy, DateTime? from, DateTime? to, int? typeId, string? search,
            int pageNumber, int pageSize);

        Task<ErrorOr<int>> CountSentByAdminAsync(
            string createdBy, DateTime? from, DateTime? to, int? typeId, string? search);
        Task<ErrorOr<List<Notification>>> GetDueScheduledAsync(DateTime nowUtc);
        Task CreateAsync(Notification n);
        Task BroadcastToCustomersAsync(Guid notificationId, string customerRoleId);

        public Task<ErrorOr<List<NotificationVm>>> GetInboxAsync(string userId, int page, int size, int? typeId);
        Task<ErrorOr<int>> GetUnreadCountAsync(string userId);
        Task MarkReadAsync(Guid notificationUserId, string userId);

        Task<ErrorOr<string>> MarkSentAsync(Guid id, string byUserId);

        Task<List<string>> GetAllCustomerUserIdsAsync();
        Task BroadcastToUserAsync(Guid notificationId, string userId);
        public Task UpdateAsync(Notification n);
        Task DeleteAsync(Guid id, string lastUpdatedBy);
    }
}
