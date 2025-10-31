using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Api.Notifications;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Chat;
using STM.Application.Services;

namespace STM.Api.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _service;
        private readonly IPusher _pusher;

        public ChatController(IChatService service, IPusher pusher)
        {
            _service = service;
            _pusher = pusher;
        }

        /// <summary>
        /// Tạo hoặc lấy phòng chat giữa các bên (Customer / Shop / CSKH)
        /// </summary>
        [HttpPost("start")]
        [Authorize]
        public async Task<Result> StartChatAsync([FromBody] StartChatRequest req)
        {
            var result = await _service.GetOrCreateRoomAsync(
                req.CustomerId,
                req.ShopId,
                req.SupportId,
                req.OrderId,
                req.ProductId
            );

            return result.Match(
                value => new { RoomId = value }.ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Gửi tin nhắn (text hoặc file)
        /// </summary>
        [HttpPost("send")]
        [Authorize]
        public async Task<Result> SendAsync([FromBody] SendMessageRequest req)
        {
            var result = await _service.SaveMessageAsync(
                req.RoomId,
                req.ReceiverId,
                req.Content,
                req.FileUrl,
                req.FileType
            );

            return await result.MatchAsync(
                async value =>
                {
                    // Push thông báo cho người nhận

                    await _pusher.PushUserAsync(req.ReceiverId.ToString(), new
                    {
                        type = "NewChatMessage",
                        roomId = req.RoomId,
                        senderId = User.FindFirst("nameid")?.Value,
                        receiverId = req.ReceiverId,
                        content = req.Content,
                        fileUrl = req.FileUrl,
                        fileType = req.FileType,
                        sentAt = DateTime.UtcNow
                    });

                    return "Gửi tin nhắn thành công".ToResultOk();
                },
                errors => Task.FromResult(errors.ToResultError()));
        }

        /// <summary>
        /// Lấy lịch sử chat trong 1 phòng
        /// </summary>
        [HttpPost("history")]
        [Authorize]
        public async Task<Result> GetHistoryAsync([FromBody] ChatHistoryRequest req)
        {
            var result = await _service.GetMessagesAsync(req.RoomId, req.Page, req.Size);
            return result.Match(
                value => value.ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Lấy danh sách phòng chat mà người dùng hiện tại tham gia
        /// </summary>
        [HttpGet("my-rooms")]
        [Authorize]
        public async Task<Result> GetMyRoomsAsync()
        {
            var result = await _service.GetMyRoomsAsync();
            return result.Match(
                value => value.ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Upload file đính kèm trong chat
        /// </summary>
        [HttpPost("upload")]
        [Authorize]
        [RequestSizeLimit(50_000_000)]
        public async Task<Result> UploadFileAsync([FromForm] UploadFileRequest req)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "chat_files");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(req.File.FileName)}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await req.File.CopyToAsync(stream);

            var fileUrl = $"/chat_files/{fileName}";
            var fileType = req.File.ContentType.StartsWith("image/") ? "Image" : "File";

            var result = await _service.SaveMessageAsync(
                req.RoomId,
                req.ReceiverId,
                $"[File] {req.File.FileName}",
                fileUrl,
                fileType
            );

            return await result.MatchAsync(
                async _ =>
                {
                    await _pusher.PushUserAsync(req.ReceiverId.ToString(), new
                    {
                        type = "NewChatMessage",
                        roomId = req.RoomId,
                        senderId = User.FindFirst("nameid")?.Value,
                        receiverId = req.ReceiverId,
                        content = $"[File] {req.File.FileName}",
                        fileUrl,
                        fileType,
                        sentAt = DateTime.UtcNow
                    });

                    return new { FileUrl = fileUrl, FileType = fileType }.ToResultOk();
                },
                errors => Task.FromResult(errors.ToResultError()));
        }
    }
}
