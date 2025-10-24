using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Infrastructure.Repositories;

public class FlashRepository : IFlashRepository
{
    private const string FlashItemTable = "flash_item";

    // Event 
    public async Task<ErrorOr<(PaginatedList<FlashEventRow> Events, List<FlashItem> Items)>>
    GetByDateSlotWithItemsPaged(DateOnly? date, int? slotId,
                                string? ownerType, Guid? shopId, string status,
                                int pageNumber, int pageSize, string? searchText)
    {
        var evRows = await DBMA.GetListAsync<FlashEventRow>("usp_FlashEvent_ByDateSlot_Paged", new
        {
            EventDate = date.HasValue ? date.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
            SlotId = slotId,               
            OwnerType = ownerType,
            ShopId = shopId,
            Status = string.IsNullOrWhiteSpace(status) ? "ALL" : status,
            Text = searchText,
            PageNumber = pageNumber,
            PageSize = pageSize
        });
        if (evRows.IsError) return evRows.Errors;

        var count = await DBMA.ExecStoreScalarAsync<int>("usp_FlashEvent_ByDateSlot_Count", new
        {
            EventDate = date.HasValue ? date.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
            SlotId = slotId,
            OwnerType = ownerType,
            ShopId = shopId,
            Status = string.IsNullOrWhiteSpace(status) ? "ALL" : status,
            Text = searchText
        });
        if (count.IsError) return count.Errors;

        var events = evRows.Value.Select(r => new FlashEventRow
        {
            Id = r.Id,
            Name = r.Name,
            OwnerType = r.OwnerType,
            ShopId = r.ShopId,
            EventDate = r.EventDate,
            SlotId = r.SlotId,
            Status = r.Status
        }).ToList();

        var paged = new PaginatedList<FlashEventRow>(count.Value, events);

        if (events.Count == 0)
            return (paged, new List<FlashItem>());

        var idsJson = System.Text.Json.JsonSerializer.Serialize(events.Select(e => e.Id).ToArray());
        var items = await DBMA.GetListAsync<FlashItem>("usp_FlashItem_ByEventIds", new
        {
            EventIds = idsJson,
            OnlyActive = 1
        });
        if (items.IsError) return items.Errors;

        return (paged, items.Value);
    }


    public Task CreateEvent(FlashEvent e)
        => DBMA.ExecStoreAsync("usp_FlashEvent_Create", new
        {
            Id = e.Id,
            Name = e.Name,
            OwnerType = e.OwnerType,
            ShopId = e.ShopId,
            EventDate = e.EventDate.ToDateTime(TimeOnly.MinValue),
            SlotId = e.SlotId,
            CreatedBy = e.CreatedBy
        });

    public Task UpdateEvent(FlashEvent e)
        => DBMA.ExecStoreAsync("usp_FlashEvent_Update", new
        {
            Id = e.Id,
            Name = e.Name,                               
            EventDate = e.EventDate.ToDateTime(TimeOnly.MinValue),
            SlotId = e.SlotId,
            Status = e.Status,
            LastUpdatedBy = e.LastUpdatedBy
        });

    public Task DeleteEvent(Guid id, string updatedBy)
        => DBMA.ExecStoreAsync("usp_FlashEvent_Delete", new { Id = id, By = updatedBy });

    public Task<ErrorOr<List<dynamic>>> GetSlotCalendar(DateTime fromDate, DateTime toDate)
        => DBMA.GetListAsync<dynamic>("usp_FlashSlot_Calendar", new
        {
            From = fromDate.Date,
            To = toDate.Date
        });

    // Item

    public Task<ErrorOr<Success>> CreateItems(IEnumerable<FlashItem> rows, CancellationToken ct = default)
    {
        var dt = rows.Select(x => new
        {
            Id = x.Id,
            EventId = x.EventId,
            ShopId = x.ShopId,
            ProductId = x.ProductId,
            FlashPrice = x.FlashPrice,
            StockCommitted = x.StockCommitted,
            Reserved = x.Reserved,            
            Sold = x.Sold,                    
            PerUserLimit = x.PerUserLimit,
            SortWeight = x.SortWeight,
            Status = x.Status,
            IsDeleted = x.IsDeleted,
            CreatedBy = x.CreatedBy,
            CreatedAt = x.CreatedAt,
            LastUpdatedBy = x.LastUpdatedBy,
            LastUpdatedAt = x.LastUpdatedAt
        }).ToDataTable();

        return DBMA.BulkMergeAsync(dt, FlashItemTable, cancellationToken: ct);
    }

    public async Task<ErrorOr<Success>> UpdateItems(IEnumerable<FlashItem> rows, CancellationToken ct = default)
    {
        var payload = rows.Select(x => new {
            Id = x.Id,
            FlashPrice = (long?)x.FlashPrice,      
            StockCommitted = (int?)x.StockCommitted,
            PerUserLimit = (int?)x.PerUserLimit,
            SortWeight = (int?)x.SortWeight,
            Status = string.IsNullOrEmpty(x.Status) ? null : x.Status,
            IsDeleted = (bool?)x.IsDeleted,
            LastUpdatedBy = x.LastUpdatedBy,
            LastUpdatedAt = x.LastUpdatedAt
        });

        var json = System.Text.Json.JsonSerializer.Serialize(payload);

        var res = await DBMA.ExecStoreAsync("usp_FlashItem_BulkUpdate", new { Json = json }, cancellationToken: ct);
        if (res.IsError) return res.Errors;
        return Result.Success;
    }

    public Task DeleteItemAsync(Guid id, string updatedBy)
    => DBMA.ExecStoreAsync("usp_FlashItem_Delete", new { Id = id, By = updatedBy });

    public Task<ErrorOr<List<FlashItemVM>>> GetItemsByEvent(Guid eventId)
        => DBMA.GetListAsync<FlashItemVM>("usp_FlashItem_ListByEvent", new { EventId = eventId });

    public Task<ErrorOr<List<FlashItemVM>>> GetItemsBySlot(DateTime eventDate, int slotId)
        => DBMA.GetListAsync<FlashItemVM>("usp_Flash_ItemsBySlot", new
        {
            EventDate = eventDate.Date,
            SlotId = slotId
        });

    // Reserve / Commit 
    public async Task<ErrorOr<Guid>> Reserve(Guid itemId, Guid userId, int qty, int ttlSeconds)
    {
        var rid = Guid.CreateVersion7();
        var res = await DBMA.ExecStoreAsync("usp_Flash_Reserve", new
        {
            ReservationId = rid,
            ItemId = itemId,
            UserId = userId,
            Qty = qty,
            TtlSeconds = ttlSeconds
        });
        if (res.IsError) return res.Errors;
        return rid;
    }

    public Task<ErrorOr<Success>> Commit(Guid reservationId, Guid orderId)
        => DBMA.ExecStoreAsync("usp_Flash_Commit", new
        {
            ReservationId = reservationId,
            OrderId = orderId
        }).ContinueWith(t => t.Result.IsError ? (ErrorOr<Success>)t.Result.Errors : Result.Success);
}
