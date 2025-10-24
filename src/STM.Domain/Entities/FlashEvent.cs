using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;

public sealed class FlashEvent : AuditableEntity<Guid>
{
    public FlashEvent() { Id = Guid.CreateVersion7(); }
    public string Name { get; set; } = default!;
    public string OwnerType { get; set; } = "SHOP";       
    public Guid? ShopId { get; set; }                    
    public DateOnly EventDate { get; set; }
    public int SlotId { get; set; }        
    public string Status { get; set; } = "DRAFT";         
    public bool IsDeleted { get; set; }
}

public sealed class FlashEventRow
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string OwnerType { get; set; } = default!;
    public Guid? ShopId { get; set; }                
    public DateTime EventDate { get; set; }          
    public byte SlotId { get; set; }                  
    public string Status { get; set; } = default!;
}
