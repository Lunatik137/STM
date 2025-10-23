using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;

public sealed class FlashReservation : AuditableEntity<Guid>
{
    public FlashReservation() { Id = Guid.CreateVersion7(); }
    public Guid ItemId { get; set; }
    public Guid UserId { get; set; }
    public int Qty { get; set; }
    public DateTime ExpiresAt { get; set; }               
    public string Status { get; set; } = "RESERVED";      
    public Guid? OrderId { get; set; }
}
