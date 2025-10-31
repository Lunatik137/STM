using BSS;
using ErrorOr;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Chat;
using STM.Domain.Entities;

namespace STM.Application.Services
{
    public interface IChatService
    {
        Task<ErrorOr<Guid>> GetOrCreateRoomAsync(Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId);
        Task<ErrorOr<Success>> SaveMessageAsync(Guid roomId, Guid receiverId, string content, string? fileUrl = null, string? fileType = null);
        Task<ErrorOr<List<ChatMessage>>> GetMessagesAsync(Guid roomId, int page, int size);
        Task<ErrorOr<List<ChatRoomVM>>> GetMyRoomsAsync();
    }

    public class ChatService : IChatService
    {
        private readonly IChatRepository _repo;
        private readonly IUser _user;

        public ChatService(IChatRepository repo, IUser user)
        {
            _repo = repo;
            _user = user;
        }

        public async Task<ErrorOr<Guid>> GetOrCreateRoomAsync(Guid? customerId, Guid? shopId, Guid? supportId, Guid? orderId, Guid? productId)
        {
            string roomType = (customerId, shopId, supportId) switch
            {
                (not null, not null, _) => "CustomerToShop",
                (not null, null, not null) => "CustomerToSupport",
                (null, not null, not null) => "ShopToSupport",
                _ => throw new InvalidOperationException("Không xác định được loại phòng.")
            };

            var existed = await _repo.FindRoomAsync(customerId, shopId, supportId, orderId, productId);
            if (existed.IsError) return ErrorOr.Error.Unexpected(description: "Không tìm thấy phòng chat.");
            if (existed.Value != null) return existed.Value.Id;

            var roomId = Guid.NewGuid();
            await _repo.CreateRoomAsync(roomId, roomType, customerId, shopId, supportId, orderId, productId);
            return roomId;
        }

        public async Task<ErrorOr<Success>> SaveMessageAsync(
            Guid roomId,
            Guid receiverId,
            string content,
            string? fileUrl = null,
            string? fileType = null)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ErrorOr.Error.Unauthorized(description: "Người dùng chưa đăng nhập.");

            if (!Guid.TryParse(_user.Id, out Guid senderId))
                return ErrorOr.Error.Validation(description: "User ID không hợp lệ.");

            var id = Guid.NewGuid();

            await _repo.SaveMessageAsync(
                id,
                roomId,
                senderId,
                receiverId,
                content,
                fileUrl,
                fileType
             );

            return ErrorOr.Result.Success;

        }


        public async Task<ErrorOr<List<ChatMessage>>> GetMessagesAsync(Guid roomId, int page, int size)
        {
            int limit = Math.Min(size, 100);
            int offset = (page - 1) * limit;
            var list = await _repo.GetMessagesAsync(roomId, limit, offset);
            if (list.IsError) return list.Errors;
            return list.Value;
        }

        public async Task<ErrorOr<List<ChatRoomVM>>> GetMyRoomsAsync()
        {

            if (string.IsNullOrWhiteSpace(_user.Id))
                return await Task.FromResult<ErrorOr<List<ChatRoomVM>>>(ErrorOr.Error.Unauthorized(description: "Người dùng chưa đăng nhập."));

            var result = await _repo.GetMyRoomsAsync(Guid.Parse(_user.Id!));
            if (result.IsError) return result.Errors;
            return result.Value!;
        }

    }
}
