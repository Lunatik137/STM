using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Notification;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private const string CustomerRoleId = "f47ac10b-58cc-4372-a567-0e02b2c3d479";
        public Task CreateAsync(Notification n)
        => DBMA.ExecStoreAsync("usp_Notification_Create", new
        {
            Id = n.Id,
            Title = n.Title,
            Message = n.Message,
            ImageUrl = n.ImageUrl,
            LinkUrl = n.LinkUrl,
            TypeId = n.TypeId,
            Priority = n.Priority,
            CreatedBy = n.CreatedBy,
            ScheduledAt = n.ScheduledAt,
            TargetUserId = n.TargetUserId
        });

        public Task BroadcastToCustomersAsync(Guid notificationId, string customerRoleId)
            => DBMA.ExecStoreAsync("usp_Notification_BroadcastToCustomers", new
            {
                NotificationId = notificationId,
                CustomerRoleId = customerRoleId
            });

        public Task<ErrorOr<List<NotificationVm>>> GetInboxAsync(string userId, int page, int size, int? typeId)
  => DBMA.GetListAsync<NotificationVm>("usp_Notification_GetInbox",
      new { UserId = userId, PageNumber = page, PageSize = size, TypeId = typeId });

        public Task<ErrorOr<int>> GetUnreadCountAsync(string userId)
            => DBMA.ExecStoreScalarAsync<int>("usp_Notification_CountUnread", new { UserId = userId });

        public Task MarkReadAsync(Guid notificationUserId, string userId)
            => DBMA.ExecStoreAsync("usp_Notification_MarkRead",
                new { NotificationUserId = notificationUserId, UserId = userId });

        public async Task<List<string>> GetAllCustomerUserIdsAsync()
        {
            var res = await DBMA.GetListAsync <string> (
                "usp_Notification_GetAllCustomerUserIds",
                new { CustomerRoleId });

            return res.IsError ? new List<string>() : res.Value.ToList();
        }

        public Task BroadcastToUserAsync(Guid notificationId, string userId)
            => DBMA.ExecStoreAsync("usp_Notification_BroadcastToUser",
            new { NotificationId = notificationId, UserId = userId });

        public Task UpdateAsync(Notification n)
            => DBMA.ExecStoreAsync("usp_Notification_Update", new
                {
                    Id = n.Id,
                    n.Title,
                    n.Message,
                    n.ImageUrl,
                    n.LinkUrl,
                    n.TypeId,
                    n.Priority,
                    n.LastUpdatedBy
            });

        public Task DeleteAsync(Guid id, string lastUpdatedBy)
          => DBMA.ExecStoreAsync("usp_Notification_Delete", new { Id = id, LastUpdatedBy = lastUpdatedBy});

        public Task<ErrorOr<List<AdminSentNotificationVm>>> GetSentByAdminAsync(
    string createdBy, DateTime? from, DateTime? to, int? typeId, string? search,
    int pageNumber, int pageSize)
    => DBMA.GetListAsync<AdminSentNotificationVm>(
        "usp_Notification_GetSentByAdmin",
        new
        {
            CreatedBy = createdBy,
            From = from,
            To = to,
            TypeId = typeId,
            Search = search,
            PageNumber = pageNumber,
            PageSize = pageSize
        });

        public Task<ErrorOr<int>> CountSentByAdminAsync(
            string createdBy, DateTime? from, DateTime? to, int? typeId, string? search)
            => DBMA.ExecStoreScalarAsync<int>(
                "usp_Notification_CountSentByAdmin",
                new
                {
                    CreatedBy = createdBy,
                    From = from,
                    To = to,
                    TypeId = typeId,
                    Search = search
                });

        public Task<ErrorOr<List<Notification>>> GetDueScheduledAsync(DateTime nowUtc)
    => DBMA.GetListAsync<Notification>("usp_Notification_GetDueScheduled", new { NowUtc = nowUtc });

        public Task<ErrorOr<Notification?>> GetByIdAsync(Guid id)
    => DBMA.GetOneAsync<Notification>("usp_Notification_GetById", new { Id = id });

        public Task<ErrorOr<string>> MarkSentAsync(Guid id, string byUserId)
    => DBMA.ExecStoreAsync("usp_Notification_MarkSent", new { Id = id, By = byUserId }).ContinueWith<ErrorOr<string>>(_ => "");
    }
}
