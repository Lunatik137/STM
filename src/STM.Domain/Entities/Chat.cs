using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public sealed class ChatRoom: AuditableEntity<Guid>
    {
        public ChatRoom() {
            Id = Guid.CreateVersion7();
        }
        public string RoomType { get; set; } = "";
        public Guid? CustomerId { get; set; } 
        public Guid? ShopId { get; set; } 
        public Guid? SupportId { get; set; } 
        public Guid? OrderId { get; set; } 
        public Guid? ProductId { get; set; }
    }

    public sealed class ChatMessage: AuditableEntity<Guid>
    {
        public ChatMessage() {
            Id = Guid.CreateVersion7();
        }
        public Guid RoomId { get; set; }
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public string Content { get; set; } = "";
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}
