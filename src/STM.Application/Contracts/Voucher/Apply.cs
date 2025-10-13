using FluentValidation;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Application.Contracts.Voucher;

// Request
public sealed record ApplyVoucherByOrderRequest(
    string OrderId,            // bắt buộc
    string? VoucherId,         // có thể null
    string? Code               // có thể null
);

// Validator
public sealed class ApplyVoucherByOrderRequestValidator
    : AbstractValidator<ApplyVoucherByOrderRequest>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IVoucherRepository _voucherRepo;
    private readonly IUser _user;
    public ApplyVoucherByOrderRequestValidator(
        IOrderRepository orderRepo,
        IVoucherRepository voucherRepo,
        IUser user)
    {
        _orderRepo = orderRepo;
        _voucherRepo = voucherRepo;
        _user = user;

        RuleFor(x => x.OrderId)
            .NotEmpty().Must(s => Guid.TryParse(s, out _))
            .WithMessage("OrderId không đúng định dạng GUID")
            .MustAsync(async (s, ct) =>
            {
                if (!Guid.TryParse(s, out var oid)) return false;

                var core = await _orderRepo.GetCoreInfoAsync(oid);
                if (core.IsError || core.Value is null) return false;

                return Guid.TryParse(core.Value.CustomerId, out var cust)
                       && Guid.TryParse(_user.Id, out var current)
                       && cust == current;
            })
            .WithMessage("Đơn hàng không tồn tại");

        // Ít nhất 1 trong 2: VoucherId hoặc Code
        RuleFor(x => x)
            .Must(r =>
                (!string.IsNullOrWhiteSpace(r.VoucherId) && Guid.TryParse(r.VoucherId, out _))
                || !string.IsNullOrWhiteSpace(r.Code)
            )
            .WithMessage("Cần VoucherId (GUID) hoặc Code");

        // Nếu có VoucherId thì tồn tại
        When(x => !string.IsNullOrWhiteSpace(x.VoucherId), () =>
        {
            RuleFor(x => x.VoucherId!)
                .Must(s => Guid.TryParse(s, out _)).WithMessage("VoucherId không đúng định dạng GUID")
                .MustAsync(async (s, ct) =>
                {
                    Guid.TryParse(s, out var id);
                    var got = await _voucherRepo.GetById(id);
                    return !got.IsError && got.Value is not null && !got.Value.IsDeleted;
                })
                .WithMessage("VoucherId không tồn tại");
        });

        // Nếu dùng Code thì phải tồn tại voucher theo code
        When(x => string.IsNullOrWhiteSpace(x.VoucherId) && !string.IsNullOrWhiteSpace(x.Code), () =>
        {
            RuleFor(x => x.Code!)
                .MaximumLength(30)
                .MustAsync(async (code, ct) =>
                {
                    var got = await _voucherRepo.GetByCodeAsync(code!);
                    return !got.IsError && got.Value is not null && !got.Value.IsDeleted;
                })
                .WithMessage("Voucher code không tồn tại");
        });

        // Các rule nghiệp vụ phụ thuộc order + voucher (time, status, min order, shop match, loại)
        RuleFor(x => x)
    .MustAsync(async (r, ct) =>
    {
        Guid.TryParse(r.OrderId, out var orderId);
        var ord = await _orderRepo.GetCoreInfoAsync(orderId);
        if (ord.IsError || ord.Value is null) return false;

        var v = !string.IsNullOrWhiteSpace(r.VoucherId)
                ? await _voucherRepo.GetById(Guid.Parse(r.VoucherId!))
                : await _voucherRepo.GetByCodeAsync(r.Code!);
        if (v.IsError || v.Value is null || v.Value.IsDeleted) return false;

        var o = ord.Value;
        var vc = v.Value;

        // trạng thái/thời gian
        if (vc.Status != "ACTIVE" || DateTime.UtcNow < vc.StartAt || DateTime.UtcNow > vc.EndAt)
            return false;

        // SHOP: parse ShopId của order trước khi so sánh với vc.ShopId (Guid?)
        if (vc.VoucherType == "SHOP")
        {
            if (!vc.ShopId.HasValue) return false;
            if (!Guid.TryParse(o.ShopId, out var ordShopId)) return false;
            if (vc.ShopId.Value != ordShopId) return false;
        }

        // min order
        if (o.TotalAmount < vc.MinOrderAmount) return false;

        // loại áp dụng
        if (vc.VoucherType == "SHIPPING")
        {
            if (o.ShippingFee <= 0) return false;
        }
        else
        {
            if (o.MerchandiseSubtotal <= 0) return false;
        }

        // quota tổng
        if (vc.TotalQuota is int tq)
        {
            var usedTotal = await _voucherRepo.GetVoucherTotalUsedAsync(vc.Id);
            if (usedTotal.IsError) return false;       
            if (usedTotal.Value >= tq) return false;
        }

        if (vc.PerUserQuota is int puq)
        {
            if (!Guid.TryParse(o.CustomerId, out var custIdGuid)) return false;

            var usedByUser = await _voucherRepo.GetVoucherUsedByUserAsync(vc.Id, custIdGuid);
            if (usedByUser.IsError) return false;        
            if (usedByUser.Value >= puq) return false;
        }

        return true;
    })
    .WithMessage("Voucher không đủ điều kiện áp dụng cho đơn này");
    }
}
