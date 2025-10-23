using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;

public sealed class FlashPurchase : AuditableEntity<Guid>
{
    public FlashPurchase() { Id = Guid.CreateVersion7(); }
    public Guid ItemId { get; set; }
    public Guid UserId { get; set; }
    public int Qty { get; set; }
    public Guid UsedOrderId { get; set; }
    public DateTime UsedAt { get; set; }
}
