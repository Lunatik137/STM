using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Chat
{
    public class StartChatRequest
    {
        public Guid? CustomerId { get; set; }
        public Guid? ShopId { get; set; }
        public Guid? SupportId { get; set; }
        public Guid? OrderId { get; set; }
        public Guid? ProductId { get; set; }
    }

    public class SendMessageRequest
    {
        public Guid RoomId { get; set; }
        public Guid ReceiverId { get; set; }
        public string Content { get; set; } = "";
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
    }

    public class UploadFileRequest
    {
        public Guid RoomId { get; set; }
        public Guid ReceiverId { get; set; }
        public IFormFile File { get; set; } = default!;
    }

    public class ChatHistoryRequest
    {
        public Guid RoomId { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 50;
    }

    public sealed class ChatRoomVM
    {
        public Guid RoomId { get; set; }
        public string RoomType { get; set; } = "";
        public Guid? CustomerId { get; set; }
        public Guid? ShopId { get; set; }
        public Guid? SupportId { get; set; }
        public Guid? OrderId { get; set; }
        public Guid? ProductId { get; set; }
    }
}
