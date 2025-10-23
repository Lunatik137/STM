using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;

public sealed class FlashItem : AuditableEntity<Guid>
{
    public FlashItem() { Id = Guid.CreateVersion7(); }
    public Guid EventId { get; set; }
    public Guid ShopId { get; set; }
    public Guid ProductId { get; set; }

    public long FlashPrice { get; set; }
    public int StockCommitted { get; set; }
    public int Reserved { get; set; }
    public int Sold { get; set; }
    public int PerUserLimit { get; set; } = 1;
    public int SortWeight { get; set; } = 0;

    public string Status { get; set; } = "ACTIVE";
    public bool IsDeleted { get; set; }
}

public sealed class FlashItemVM 
{
    public FlashItemVM() { }
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid ShopId { get; set; }
    public Guid ProductId { get; set; }

    public long FlashPrice { get; set; }
    public int StockCommitted { get; set; }
    public int Reserved { get; set; }
    public int Sold { get; set; }
    public int PerUserLimit { get; set; } = 1;
    public int SortWeight { get; set; } = 0;
    public string Status { get; set; } = "ACTIVE";
    public bool IsDeleted { get; set; }
}
