using FluentValidation;
using STM.Application.Common.Repositories;

namespace STM.Application.Contracts.Voucher;

public sealed record ApplyManyByOrderIdsRequest(
    string OrderId,
    string? ShopVoucherId,
    string? SystemVoucherId,
    string? ShippingVoucherId
);


public sealed class ApplyManyByOrderIdsRequestValidator
    : AbstractValidator<ApplyManyByOrderIdsRequest>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IVoucherRepository _voucherRepo;

    public ApplyManyByOrderIdsRequestValidator(
        IOrderRepository orderRepo,
        IVoucherRepository voucherRepo)
    {
        _orderRepo = orderRepo;
        _voucherRepo = voucherRepo;

        // OrderId hợp lệ & tồn tại
        RuleFor(x => x.OrderId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("OrderId không được để trống")
            .Must(s => Guid.TryParse(s, out _)).WithMessage("OrderId không đúng định dạng GUID")
            .MustAsync(async (s, ct) =>
            {
                Guid.TryParse(s, out var id);
                var got = await _orderRepo.GetCoreInfoAsync(id);
                return !got.IsError && got.Value is not null;
            })
            .WithMessage("Đơn hàng không tồn tại");

        // Tối thiểu phải có 1 voucherId
        RuleFor(x => x)
            .Must(r =>
                !string.IsNullOrWhiteSpace(r.ShopVoucherId) ||
                !string.IsNullOrWhiteSpace(r.SystemVoucherId) ||
                !string.IsNullOrWhiteSpace(r.ShippingVoucherId)
            )
            .WithMessage("Cần ít nhất 1 voucher Id");

        // Mỗi voucherId nếu có: phải là GUID & tồn tại & đúng loại
        When(x => !string.IsNullOrWhiteSpace(x.ShopVoucherId), () =>
        {
            RuleFor(x => x.ShopVoucherId!)
                .Must(s => Guid.TryParse(s, out _)).WithMessage("ShopVoucherId không đúng định dạng GUID")
                .MustAsync(async (sid, ct) =>
                {
                    Guid.TryParse(sid, out var id);
                    var v = await _voucherRepo.GetById(id);
                    return !v.IsError && v.Value is not null && !v.Value.IsDeleted
                           && v.Value.VoucherType == "SHOP";
                })
                .WithMessage("ShopVoucherId không tồn tại hoặc không phải voucher SHOP");
        });

        When(x => !string.IsNullOrWhiteSpace(x.SystemVoucherId), () =>
        {
            RuleFor(x => x.SystemVoucherId!)
                .Must(s => Guid.TryParse(s, out _)).WithMessage("SystemVoucherId không đúng định dạng GUID")
                .MustAsync(async (sid, ct) =>
                {
                    Guid.TryParse(sid, out var id);
                    var v = await _voucherRepo.GetById(id);
                    return !v.IsError && v.Value is not null && !v.Value.IsDeleted
                           && v.Value.VoucherType == "SYSTEM";
                })
                .WithMessage("SystemVoucherId không tồn tại hoặc không phải voucher SYSTEM");
        });

        When(x => !string.IsNullOrWhiteSpace(x.ShippingVoucherId), () =>
        {
            RuleFor(x => x.ShippingVoucherId!)
                .Must(s => Guid.TryParse(s, out _)).WithMessage("ShippingVoucherId không đúng định dạng GUID")
                .MustAsync(async (sid, ct) =>
                {
                    Guid.TryParse(sid, out var id);
                    var v = await _voucherRepo.GetById(id);
                    return !v.IsError && v.Value is not null && !v.Value.IsDeleted
                           && v.Value.VoucherType == "SHIPPING";
                })
                .WithMessage("ShippingVoucherId không tồn tại hoặc không phải voucher SHIPPING");
        });

        // Rule tổng hợp: time/status/minOrder/shop/quota cho từng voucher đã nhập
        RuleFor(x => x).MustAsync(async (r, ct) =>
        {
            // Lấy order core info
            if (!Guid.TryParse(r.OrderId, out var orderId)) return false;
            var ord = await _orderRepo.GetCoreInfoAsync(orderId);
            if (ord.IsError || ord.Value is null) return false;
            var o = ord.Value;

            // Parse GUIDs của order để so sánh
            if (!Guid.TryParse(o.ShopId, out var ordShopId)) return false;
            if (!Guid.TryParse(o.CustomerId, out var custIdGuid)) return false;

            async Task<bool> Check(Guid id, string expectType)
            {
                var got = await _voucherRepo.GetById(id);
                if (got.IsError || got.Value is null || got.Value.IsDeleted) return false;
                var v = got.Value;

                // đúng loại
                if (!string.Equals(v.VoucherType, expectType, StringComparison.OrdinalIgnoreCase))
                    return false;

                // trạng thái & thời gian hiệu lực
                if (!string.Equals(v.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase)) return false;
                var now = DateTime.UtcNow;
                if (now < v.StartAt || now > v.EndAt) return false;

                // shop match nếu SHOP
                if (expectType == "SHOP")
                {
                    if (v.ShopId is null) return false;
                    if (v.ShopId.Value != ordShopId) return false;
                }

                // min order (tính trên tổng đơn)
                if (o.TotalAmount < v.MinOrderAmount) return false;

                // loại và base amount
                if (expectType == "SHIPPING")
                {
                    if (o.ShippingFee <= 0) return false;
                }
                else
                {
                    if (o.MerchandiseSubtotal <= 0) return false;
                }

                // quota: NULL = không giới hạn
                if (v.TotalQuota is int tq)
                {
                    var usedTotal = await _voucherRepo.GetVoucherTotalUsedAsync(v.Id);
                    if (usedTotal.IsError || usedTotal.Value >= tq) return false;
                }
                if (v.PerUserQuota is int puq)
                {
                    var usedByUser = await _voucherRepo.GetVoucherUsedByUserAsync(v.Id, custIdGuid);
                    if (usedByUser.IsError || usedByUser.Value >= puq) return false;
                }

                return true;
            }

            // kiểm tra từng voucher nếu có
            if (!string.IsNullOrWhiteSpace(r.ShopVoucherId))
            {
                if (!Guid.TryParse(r.ShopVoucherId, out var id)) return false;
                if (!await Check(id, "SHOP")) return false;
            }
            if (!string.IsNullOrWhiteSpace(r.SystemVoucherId))
            {
                if (!Guid.TryParse(r.SystemVoucherId, out var id)) return false;
                if (!await Check(id, "SYSTEM")) return false;
            }
            if (!string.IsNullOrWhiteSpace(r.ShippingVoucherId))
            {
                if (!Guid.TryParse(r.ShippingVoucherId, out var id)) return false;
                if (!await Check(id, "SHIPPING")) return false;
            }

            return true;
        })
        .WithMessage("Một hoặc nhiều voucher không đủ điều kiện áp dụng cho đơn này");
    }
}
