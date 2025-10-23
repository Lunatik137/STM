using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.AttributeValue;
using STM.Application.Contracts.Flash;
using STM.Application.Contracts.Flash.Event;
using STM.Application.Contracts.Flash.Item;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services;

public interface IFlashService
{
    // Event
    Task<ErrorOr<PaginatedList<FlashEvent>>> GetEventsAsync(GetFlashEventsRequest r);
    Task<ErrorOr<Success>> AdminCreateEventAsync(AdminCreateFlashEventRequest r);
    Task<ErrorOr<Success>> ShopCreateEventAsync(ShopCreateFlashEventRequest r);
    Task<ErrorOr<Success>> UpdateEventAsync(UpdateFlashEventRequest r);
    Task<ErrorOr<Success>> DeleteEventAsync(Guid id);

    // Calendar
    Task<ErrorOr<List<dynamic>>> GetSlotCalendarAsync(DateTime fromDate, DateTime toDate);

    // Item
    Task<ErrorOr<Success>> CreateItemsAsync(IEnumerable<AddFlashItemRequest> request, CancellationToken ct = default);
    Task<ErrorOr<Success>> UpdateItemsAsync(IEnumerable<UpdateFlashItemRequest> request, CancellationToken ct = default);
    Task<ErrorOr<Success>> DeleteItemAsync(Guid id);
    Task<ErrorOr<List<FlashItemVM>>> GetItemsByEventAsync(Guid eventId);
    Task<ErrorOr<List<FlashItemVM>>> GetItemsBySlotAsync(ListItemsBySlotRequest r);

    // Reserve / Commit
    Task<ErrorOr<Guid>> ReserveAsync(ReserveFlashRequest r);
    Task<ErrorOr<Success>> CommitAsync(CommitFlashRequest r);
}

public sealed class FlashService : IFlashService
{
    private readonly IFlashRepository _repo;
    private readonly IUser _user;
    public FlashService(IFlashRepository repo, IUser user)
    {
        _repo = repo;
        _user = user;
    }

    // Event 
    public async Task<ErrorOr<PaginatedList<FlashEvent>>> GetEventsAsync(GetFlashEventsRequest r)
    {
        Guid? shopId = string.IsNullOrWhiteSpace(r.ShopId) ? null : Guid.Parse(r.ShopId);
        var list = await _repo.GetEvents(r.OwnerType, shopId, r.Status ?? "ALL",
                                         r.SearchText, r.FromDate, r.ToDate,
                                         r.PageNumber, r.PageSize);
        if (list.IsError) return list.Errors;
        var cnt = await _repo.CountEvents(r.OwnerType, shopId, r.Status ?? "ALL",
                                           r.SearchText, r.FromDate, r.ToDate);
        if (cnt.IsError) return cnt.Errors;
        return new PaginatedList<FlashEvent>(cnt.Value, list.Value);
    }

    public async Task<ErrorOr<Success>> AdminCreateEventAsync(AdminCreateFlashEventRequest r)
    {
        var e = new FlashEvent
        {
            Id = Guid.CreateVersion7(),
            Name = r.Name,
            OwnerType = "PLATFORM",
            ShopId = null,
            EventDate = r.EventDate,
            SlotId = r.SlotId,
            MaxItems = r.MaxItems,
            Status = "DRAFT",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _user.Id,
            LastUpdatedAt = DateTime.UtcNow,
            LastUpdatedBy = _user.Id
        };
        await _repo.CreateEvent(e); 
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> ShopCreateEventAsync(ShopCreateFlashEventRequest r)
    {
        var e = new FlashEvent
        {
            Id = Guid.CreateVersion7(),
            Name = r.Name,
            OwnerType = "SHOP",
            ShopId = Guid.Parse(r.ShopId),
            EventDate = r.EventDate,
            SlotId = r.SlotId,
            MaxItems = r.MaxItems,
            Status = "DRAFT",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _user.Id,
            LastUpdatedAt = DateTime.UtcNow,
            LastUpdatedBy = _user.Id
        };
        await _repo.CreateEvent(e);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> UpdateEventAsync(UpdateFlashEventRequest r)
    {
        var e = new FlashEvent
        {
            Id = Guid.Parse(r.Id),
            Name = r.Name ?? default!,
            EventDate = r.EventDate ?? default,
            SlotId = r.SlotId,
            MaxItems = r.MaxItems,
            Status = r.Status ?? default!,
            LastUpdatedBy = _user.Id
        };
        await _repo.UpdateEvent(e);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> DeleteEventAsync(Guid id)
    {
        await _repo.DeleteEvent(id, _user.Id!);
        return Result.Success;
    }

    public Task<ErrorOr<List<dynamic>>> GetSlotCalendarAsync(DateTime fromDate, DateTime toDate)
        => _repo.GetSlotCalendar(fromDate, toDate);

    // Item

    public async Task<ErrorOr<Success>> CreateItemsAsync(IEnumerable<AddFlashItemRequest> request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var rows = request.Select(r => new FlashItem
        {
            Id = Guid.CreateVersion7(),
            EventId = Guid.Parse(r.EventId),
            ProductId = Guid.Parse(r.ProductId),
            ShopId = Guid.Parse(r.ShopId),
            FlashPrice = r.FlashPrice,
            StockCommitted = r.StockCommitted,
            Reserved = 0,
            Sold = 0,
            PerUserLimit = r.PerUserLimit ?? 1,
            SortWeight = r.SortWeight ?? 0,
            Status = "ACTIVE",
            IsDeleted = false,
            CreatedBy = _user.Id,          
            CreatedAt = now,
            LastUpdatedBy = _user.Id,
            LastUpdatedAt = now
        });

        var upsert = await _repo.CreateItems(rows, ct);
        if (upsert.IsError) return upsert.Errors;

        return Result.Success;
    }

    public async Task<ErrorOr<Success>> UpdateItemsAsync(IEnumerable<UpdateFlashItemRequest> request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var rows = request.Select(r => new FlashItem
        {
            Id = Guid.Parse(r.Id),
            FlashPrice = r.FlashPrice ?? 0,
            StockCommitted = r.StockCommitted ?? 0,
            PerUserLimit = r.PerUserLimit ?? 0,
            SortWeight = r.SortWeight ?? 0,
            Status = r.Status ?? "ACTIVE",
            IsDeleted = r.IsDeleted ?? false,
            LastUpdatedBy = _user.Id,
            LastUpdatedAt = now
        });

        var upsert = await _repo.UpdateItems(rows, ct);
        if (upsert.IsError) return upsert.Errors;

        return Result.Success;
    }

    public async Task<ErrorOr<Success>> DeleteItemAsync(Guid id)
    {
        await _repo.DeleteItemAsync(id, _user.Id!);
        return Result.Success;
    }

    public Task<ErrorOr<List<FlashItemVM>>> GetItemsByEventAsync(Guid eventId)
        => _repo.GetItemsByEvent(eventId);

    public Task<ErrorOr<List<FlashItemVM>>> GetItemsBySlotAsync(ListItemsBySlotRequest r)
        => _repo.GetItemsBySlot(r.EventDate.ToDateTime(TimeOnly.MinValue), r.SlotId);

    // Reserve / Commit 
    public Task<ErrorOr<Guid>> ReserveAsync(ReserveFlashRequest r)
        => _repo.Reserve(Guid.Parse(r.ItemId), Guid.Parse(_user.Id!), r.Qty, r.TtlSeconds);

    public Task<ErrorOr<Success>> CommitAsync(CommitFlashRequest r)
        => _repo.Commit(Guid.Parse(r.ReservationId), Guid.Parse(r.OrderId));
}
