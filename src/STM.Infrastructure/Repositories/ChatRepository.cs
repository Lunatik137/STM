using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Chat;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories
{
    public class ChatRepository: IChatRepository
    {
        public async Task<ErrorOr<ChatRoom?>> FindRoomAsync(Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId)
        {
            var result = await DBMA.GetOneAsync<ChatRoom>("usp_Chat_FindRoom", new
            {
                CustomerId = customerId,
                ShopId = shopId,
                SupportId = supportId,
                OrderId = orderId,
                ProductId = productId
            });
            return result;
        }

        public Task CreateRoomAsync(Guid roomId, string roomType, Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId)
            => DBMA.ExecStoreAsync("usp_Chat_CreateRoom", new
            {
                RoomId = roomId,
                RoomType = roomType,
                CustomerId = customerId,
                ShopId = shopId,
                SupportId = supportId,
                OrderId = orderId,
                ProductId = productId
            });

        public async Task<ErrorOr<Success>> SaveMessageAsync(
            Guid id,
            Guid roomId,
            Guid senderId,
            Guid receiverId,
            string content,
            string? fileUrl,
            string? fileType)
        {
            // Ép Guid -> string để khớp CHAR(36) trong MySQL
            var prms = new
            {
                Id = id,
                RoomId = roomId,
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                FileUrl = fileUrl,
                FileType = fileType
            };

            var exec = await DBMA.BulkMergeAsync(new[] { new ChatMessage { Id = id, RoomId = roomId, SenderId = senderId, ReceiverId = receiverId, Content = content, FileUrl = fileUrl, FileType = fileType, SentAt = DateTime.UtcNow } }.ToDataTable(), "chat_message");
            if (exec.IsError) return exec.Errors;

            return Result.Success;
        }

        public Task<ErrorOr<List<ChatMessage>>> GetMessagesAsync(Guid roomId, int limit, int offset)
            => DBMA.GetListAsync<ChatMessage>("usp_Chat_GetMessages", new { RoomId = roomId, Limit = limit, Offset = offset });

        public async Task<ErrorOr<List<ChatRoomVM>>> GetMyRoomsAsync(Guid userId)
        {
            var result = await DBMA.GetListAsync<ChatRoomVM>("usp_Chat_GetMyRooms", new { UserId = userId });
            if (result.IsError) return result.Errors;
            return result.Value!;
        }

            
    }
}
