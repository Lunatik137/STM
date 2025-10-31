using ErrorOr;
using STM.Application.Contracts.Chat;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories
{
    public interface IChatRepository
    {
        Task<ErrorOr<ChatRoom?>> FindRoomAsync(Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId);
        Task CreateRoomAsync(Guid roomId, string roomType, Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId);
        Task<ErrorOr<Success>> SaveMessageAsync(Guid id, Guid roomId, Guid senderId, Guid receiverId, string content, string? fileUrl, string? fileType);
        Task<ErrorOr<List<ChatMessage>>> GetMessagesAsync(Guid roomId, int limit, int offset);
        Task<ErrorOr<List<ChatRoomVM>>> GetMyRoomsAsync(Guid userId);
    }
}
