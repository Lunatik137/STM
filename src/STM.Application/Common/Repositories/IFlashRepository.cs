using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories;

public interface IFlashRepository
{
    // Event
    Task<ErrorOr<List<FlashEvent>>> GetEvents(
        string? ownerType, Guid? shopId, string status,
        string? text, DateTime? fromDate, DateTime? toDate,
        int pageNumber, int pageSize);

    Task<ErrorOr<int>> CountEvents(
        string? ownerType, Guid? shopId, string status,
        string? text, DateTime? fromDate, DateTime? toDate);

    Task CreateEvent(FlashEvent e);
    Task UpdateEvent(FlashEvent e);
    Task DeleteEvent(Guid id, string updatedBy);

    // Slot calendar 
    Task<ErrorOr<List<dynamic>>> GetSlotCalendar(DateTime fromDate, DateTime toDate);

    // Item
    Task<ErrorOr<Success>> CreateItems(IEnumerable<FlashItem> rows, CancellationToken ct = default);
    Task<ErrorOr<Success>> UpdateItems(IEnumerable<FlashItem> rows, CancellationToken ct = default);

    Task DeleteItemAsync(Guid id, string updatedBy);
    Task<ErrorOr<List<FlashItemVM>>> GetItemsByEvent(Guid eventId);
    Task<ErrorOr<List<FlashItemVM>>> GetItemsBySlot(DateTime eventDate, int slotId);

    // Reserve/Commit
    Task<ErrorOr<Guid>> Reserve(Guid itemId, Guid userId, int qty, int ttlSeconds);
    Task<ErrorOr<Success>> Commit(Guid reservationId, Guid orderId);
}
