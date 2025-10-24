using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Contracts.Flash;
using STM.Application.Contracts.Flash.Event;
using STM.Application.Contracts.Flash.Item;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/flash")]
public sealed class FlashController : ControllerBase
{
    private readonly IFlashService _svc;
    public FlashController(IFlashService svc) => _svc = svc;

    [HttpGet("events/by-date-slot")]
    public async Task<Result> GetByDateSlotWithItems(
    [FromServices] IValidator<GetByDateSlotWithItemsRequest> validator,
    [FromQuery] DateOnly? eventDate, [FromQuery] int? slotId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? searchText = null, [FromQuery] string? ownerType = null, [FromQuery] string? shopId = null, [FromQuery] string status = "ALL",
     CancellationToken ct = default)
    {
        var req = new GetByDateSlotWithItemsRequest(eventDate, slotId, pageNumber, pageSize, searchText, ownerType, shopId, status);
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();

        var res = await _svc.GetByDateSlotWithItemsPagedAsync(req);

        return res.Match(v =>
        {
            var itemsByEvent = v.Items.ToLookup(i => i.EventId);

            var data = v.Events.Data.Select(ev => new
            {
                ev.Id,
                ev.Name,
                ev.OwnerType,
                ev.ShopId,
                ev.EventDate,
                SlotId = (int)ev.SlotId, 
                ev.Status,
                items = itemsByEvent[ev.Id].Select(i => new
                {
                    i.Id,
                    i.ProductId,
                    i.ShopId,
                    i.FlashPrice,
                    i.StockCommitted,
                    i.Reserved,
                    i.Sold,
                    i.PerUserLimit,
                    i.SortWeight,
                    i.Status
                })
            });

            var payload = new
            {
                events = new
                {
                    total = v.Events.Total,
                    data
                }
            };

            return payload.ToResultOk();
        },
        errs => errs.ToResultError());
    }


    [HttpPost("events/create-admin")]
    [Authorize]
    public async Task<Result> CreateAdmin(
        [FromBody] AdminCreateFlashEventRequest req,
        [FromServices] IValidator<AdminCreateFlashEventRequest> validator,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.AdminCreateEventAsync(req);
        return res.Match(_ => "Tạo event thành công".ToResultOk(), e => e.ToResultError());
    }

    [HttpPost("events/create-shop")]
    [Authorize]
    public async Task<Result> CreateShop(
        [FromBody] ShopCreateFlashEventRequest req,
        [FromServices] IValidator<ShopCreateFlashEventRequest> validator,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.ShopCreateEventAsync(req);
        return res.Match(_ => "Tạo event thành công".ToResultOk(), e => e.ToResultError());
    }

    [HttpPut("events/update")]
    [Authorize]
    public async Task<Result> UpdateEvent(
        [FromBody] UpdateFlashEventRequest req,
        [FromServices] IValidator<UpdateFlashEventRequest> validator,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.UpdateEventAsync(req);
        return res.Match(_ => "Cập nhật event thành công".ToResultOk(), e => e.ToResultError());
    }

    [HttpDelete("events/delete")]
    [Authorize]
    public async Task<Result> DeleteEvent(Guid id)
    {
        var res = await _svc.DeleteEventAsync(id);
        return res.Match(_ => "Xóa event thành công".ToResultOk(), e => e.ToResultError());
    }

    [HttpGet("items/by-slot")]
    public async Task<Result> ItemsBySlot(
        [FromServices] IValidator<ListItemsBySlotRequest> validator,
        [FromQuery] DateOnly eventDate, [FromQuery] int slotId,
        CancellationToken ct)
    {
        var req = new ListItemsBySlotRequest(eventDate, slotId);
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        return (await _svc.GetItemsBySlotAsync(req)).ToResult();
    }

    [HttpPost("items/adds")]
    [Authorize]
    public async Task<Result> CreateItems(
    [FromBody] List<AddFlashItemRequest> request,
    [FromServices] IValidator<AddFlashItemRequest> validator,
    CancellationToken ct)
    {
        foreach (var item in request)
        {
            var vr = await validator.ValidateAsync(item, ct);
            if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        }

        var res = await _svc.CreateItemsAsync(request, ct);
        return res.Match(
            _ => "Thêm flash item thành công".ToResultOk(),
            errs => errs.ToResultError());
    }

    [HttpPut("items/updates")]
    [Authorize]
    public async Task<Result> UpdateItems(
    [FromBody] List<UpdateFlashItemRequest> request,
    [FromServices] IValidator<UpdateFlashItemRequest> validator,
    CancellationToken ct)
    {
        foreach (var item in request)
        {
            var vr = await validator.ValidateAsync(item, ct);
            if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        }

        var res = await _svc.UpdateItemsAsync(request, ct);
        return res.Match(
            _ => "Cập nhật flash item thành công".ToResultOk(),
            errs => errs.ToResultError());
    }

    [HttpDelete("items/delete")]
    [Authorize]
    public async Task<Result> DeleteItem(Guid id)
    {
        var res = await _svc.DeleteItemAsync(id);
        return res.Match(_ => "Xóa item thành công".ToResultOk(), e => e.ToResultError());
    }

    [HttpPost("reserve")]
    [Authorize]
    public async Task<Result> Reserve(
        [FromServices] IValidator<ReserveFlashRequest> validator,
        [FromBody] ReserveFlashRequest req,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.ReserveAsync(req);
        return res.Match(id => new { ReservationId = id }.ToResultOk(),
                         e => e.ToResultError());
    }

    [HttpPost("commit")]
    [Authorize]
    public async Task<Result> Commit(
        [FromServices] IValidator<CommitFlashRequest> validator,
        [FromBody] CommitFlashRequest req,
        CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(req, ct);
        if (!vr.IsValid) return vr.Errors.ToValidationErrorResult();
        var res = await _svc.CommitAsync(req);
        return res.Match(_ => "Commit thành công".ToResultOk(), e => e.ToResultError());
    }
}
