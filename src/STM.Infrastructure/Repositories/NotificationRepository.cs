using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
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
            CreatedBy = n.CreatedBy
        });

        public Task BroadcastToCustomersAsync(Guid notificationId, string customerRoleId)
            => DBMA.ExecStoreAsync("usp_Notification_BroadcastToCustomers", new
            {
                NotificationId = notificationId,
                CustomerRoleId = customerRoleId
            });

        public Task<ErrorOr<List<NotificationVm>>> GetInboxAsync(string userId, int page, int size)
            => DBMA.GetListAsync<NotificationVm>("usp_Notification_GetInbox",
                new { UserId = userId, PageNumber = page, PageSize = size });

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
    }
}
