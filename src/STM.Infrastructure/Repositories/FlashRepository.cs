using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Infrastructure.Repositories;

public class FlashRepository : IFlashRepository
{
    private const string FlashItemTable = "flash_item";

    // Event 
    public Task<ErrorOr<List<FlashEvent>>> GetEvents(
        string? ownerType, Guid? shopId, string status,
        string? text, DateTime? fromDate, DateTime? toDate,
        int pageNumber, int pageSize)
        => DBMA.GetListAsync<FlashEvent>("usp_FlashEvent_List", new
        {
            OwnerType = ownerType,
            ShopId = shopId,
            Status = string.IsNullOrWhiteSpace(status) ? "ALL" : status,
            Text = text,
            FromDate = fromDate?.Date,
            ToDate = toDate?.Date,
            PageNumber = pageNumber,
            PageSize = pageSize
        });

    public Task<ErrorOr<int>> CountEvents(
        string? ownerType, Guid? shopId, string status,
        string? text, DateTime? fromDate, DateTime? toDate)
        => DBMA.ExecStoreScalarAsync<int>("usp_FlashEvent_CountAll", new
        {
            OwnerType = ownerType,
            ShopId = shopId,
            Status = string.IsNullOrWhiteSpace(status) ? "ALL" : status,
            Text = text,
            FromDate = fromDate?.Date,
            ToDate = toDate?.Date
        });

    public Task CreateEvent(FlashEvent e)
        => DBMA.ExecStoreAsync("usp_FlashEvent_Create", new
        {
            Id = e.Id,
            Name = e.Name,
            OwnerType = e.OwnerType,
            ShopId = e.ShopId,
            EventDate = e.EventDate.ToDateTime(TimeOnly.MinValue),
            SlotId = e.SlotId,
            MaxItems = e.MaxItems,
            CreatedBy = e.CreatedBy
        });

    public Task UpdateEvent(FlashEvent e)
        => DBMA.ExecStoreAsync("usp_FlashEvent_Update", new
        {
            Id = e.Id,
            Name = e.Name,                               
            EventDate = e.EventDate,
            SlotId = e.SlotId,
            MaxItems = e.MaxItems,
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
