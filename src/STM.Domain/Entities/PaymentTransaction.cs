using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public class PaymentTransaction : Entity<Guid>
    {
        public PaymentTransaction()
        {
            Id = Guid.NewGuid();
        }
        public Guid OrderId { get; set; }
        public int PaymentMethodId { get; set; }
        public string? GatewayTransactionId { get; set; } = null!;
        public string? AppTransId { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!;
        public string PaymentUrl { get; set; } = null!;
        public string? ResponseMessage { get; set; } = null!;
        public string? RequestPayload { get; set; } = null!;
        public string? ResponsePayload { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }
    public class RefundTransaction : Entity<Guid>
    {
        public RefundTransaction()
        {
            Id = Guid.NewGuid();
        }
        public Guid PaymentTransactionId { get; set; }
        public string RefundTransactionId { get; set; } = null!;
        public decimal RefundAmount { get; set; }
        public string? RefundReason { get; set; }
        public string RefundStatus { get; set; } = null!;
        public string? RequestPayload { get; set; }
        public string? ResponsePayload { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }


}
