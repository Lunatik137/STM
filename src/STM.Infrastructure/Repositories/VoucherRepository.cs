using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Voucher;
using STM.Domain.Entities;

namespace STM.Infrastructure.Repositories;

public class VoucherRepository() : IVoucherRepository
{
    private const string TableName = "voucher";

    public async Task<ErrorOr<bool>> ExistsAsync(Guid id)
    {
        var rs = await DBMA.ExecStoreScalarAsync<int>("usp_Voucher_Exists", new { Id = id });
        if (rs.IsError) return rs.Errors;
        return rs.Value > 0;
    }
    public Task<ErrorOr<List<Voucher>>> GetAll(string? ownerType, Guid? shopId, string? voucherType,
    int pageNumber, int pageSize, string? searchText, string? status)
    => DBMA.GetListAsync<Voucher>(
         "usp_Voucher_List",
         new
         {
             OwnerType = ownerType,
             ShopId = shopId,
             Status = status ?? "ALL",
             TextSearch = searchText,
             VoucherType = voucherType,
             PageNumber = pageNumber,
             PageSize = pageSize
         });

    public Task<ErrorOr<int>> CountAll(string? ownerType, Guid? shopId, string? voucherType, string? searchText, string? status)
        => DBMA.ExecStoreScalarAsync<int>("usp_Voucher_CountAll",
             new
             {
                 OwnerType = ownerType,
                 ShopId = shopId,
                 Status = status ?? "ALL",
                 TextSearch = searchText,
                 VoucherType = voucherType
             });


    public async Task<ErrorOr<Voucher?>> GetById(Guid id)
    {
        var rs = await DBMA.GetOneAsync<VoucherRaw>("usp_Voucher_GetById", new { Id = id });
        if (rs.IsError) return rs.Errors;
        if (rs.Value is null) return (Voucher?)null;

        var r = rs.Value;

        if (!Guid.TryParse(r.Id?.Trim(), out var gid))
            return Error.Failure("ParseGuid", "Id không hợp lệ từ database.");

        Guid? shopId = null;
        if (!string.IsNullOrWhiteSpace(r.ShopId) && Guid.TryParse(r.ShopId.Trim(), out var gShop))
            shopId = gShop;

        var entity = new Voucher
        {
            Id = gid,
            Code = r.Code,
            VoucherType = r.VoucherType,
            Name = r.Name,
            OwnerType = r.OwnerType,
            ShopId = shopId,
            DiscountType = r.DiscountType,
            DiscountValue = r.DiscountValue,
            MaxDiscount = r.MaxDiscount,
            MinOrderAmount = r.MinOrderAmount,
            TotalQuota = r.TotalQuota,
            PerUserQuota = r.PerUserQuota,
            Visibility = r.Visibility,
            StartAt = r.StartAt,
            EndAt = r.EndAt,
            Status = r.Status,
            CreatedAt = r.CreatedAt,
            CreatedBy = r.CreatedBy?.Trim(),
            LastUpdatedAt = r.LastUpdatedAt ?? default,
            LastUpdatedBy = r.LastUpdatedBy?.Trim(),
            IsDeleted = r.IsDeleted
        };

        return entity;
    }

    public Task<ErrorOr<Voucher?>> GetByCodeAsync(string code)
        => DBMA.GetOneAsync<Voucher>("usp_Voucher_GetByCode", new { Code = code });

    public Task<ErrorOr<int>> GetVoucherUsedByUserAsync(Guid voucherId, Guid userId)
    => DBMA.ExecStoreScalarAsync<int>("usp_Voucher_UsedByUser",
        new { VoucherId = voucherId, UserId = userId });

    public Task<ErrorOr<int>> GetVoucherTotalUsedAsync(Guid voucherId)
        => DBMA.ExecStoreScalarAsync<int>("usp_Voucher_TotalUsed",
            new { VoucherId = voucherId });

    public Task Create(Voucher row)
        => DBMA.ExecStoreAsync("usp_Voucher_Insert", row);

    public Task<ErrorOr<Success>> UpdateAsync(UpdateVoucherRequest req, Guid updatedBy)
        => DBMA.ExecStoreAsync("usp_Voucher_Update", new
        {
            Id = req.Id,
            VoucherType = req.VoucherType,
            Code = string.IsNullOrWhiteSpace(req.Code) ? null : req.Code,
            Name = req.Name,
            ShopId = req.VoucherType == "SHOP" ? req.ShopId : null,   
            DiscountType = req.DiscountType,
            DiscountValue = req.DiscountValue,
            MaxDiscount = req.MaxDiscount,
            MinOrderAmount = req.MinOrderAmount,
            TotalQuota = req.TotalQuota,
            PerUserQuota = req.PerUserQuota,
            Visibility = req.Visibility,
            StartAt = req.StartAt,
            EndAt = req.EndAt,
            Status = req.Status,
            IsDeleted = req.IsDeleted ? 1 : 0,
            LastUpdatedBy = updatedBy
        }).ContinueWith(_ => (ErrorOr<Success>)ErrorOr.Result.Success);

    public Task Delete(Guid id, string lastUpdatedBy)
        => DBMA.ExecStoreAsync("usp_Voucher_Delete", new { ID = id, LastUpdatedBy = lastUpdatedBy });

    public Task<ErrorOr<Success>> Claim(Guid voucherId, Guid userId)
        => DBMA.ExecStoreAsync("usp_Voucher_Claim", new { VoucherId = voucherId, UserId = userId });

    public async Task<ErrorOr<(Guid voucherId, string voucherType, decimal discount)>> ApplyByOrder(Guid orderId, Guid? voucherId, string? code)
    {
        var rs = await DBMA.ExecStoreDataTableAsync<decimal>(
            "usp_Voucher_Apply", "DiscountOut",
            new { OrderId = orderId, VoucherId = voucherId, VoucherCode = string.IsNullOrWhiteSpace(code) ? null : code });

        if (rs.IsError) return rs.Errors;

        var discount = rs.Value.Out;
        var dt = rs.Value.Result;
        if (dt.Rows.Count == 0)
            return Error.Failure("Store.NoRow", "Thủ tục không trả dữ liệu.");

        var row = dt.Rows[0];
        if (!Guid.TryParse(Convert.ToString(row["VoucherId"]), out var vId))
            return Error.Failure("VoucherIdInvalid", "VoucherId không hợp lệ.");
        var vType = Convert.ToString(row["VoucherType"]) ?? string.Empty;

        return (vId, vType, discount);
    }

    public Task<ErrorOr<ApplyManyResult>> ApplyManyByOrderIdsAsync(
    Guid orderId, Guid? shopVoucherId, Guid? systemVoucherId, Guid? shippingVoucherId)
    {
        return DBMA.ExecStoreDataTableAsync<decimal>(
            "usp_Voucher_ApplyManyById", "TotalDiscount",
            new
            {
                OrderId = orderId,
                ShopVoucherId = shopVoucherId,
                SystemVoucherId = systemVoucherId,
                ShippingVoucherId = shippingVoucherId
            }
        ).ContinueWith(t =>
        {
            if (t.Result.IsError) return (ErrorOr<ApplyManyResult>)t.Result.Errors;

            var total = t.Result.Value.Out;
            var dt = t.Result.Value.Result;

            AppliedVoucher shop = new("SHOP", null, 0);
            AppliedVoucher system = new("SYSTEM", null, 0);
            AppliedVoucher shipping = new("SHIPPING", null, 0);

            foreach (System.Data.DataRow r in dt.Rows)
            {
                var type = Convert.ToString(r["VoucherType"])?.ToUpperInvariant();
                Guid? vid = Guid.TryParse(Convert.ToString(r["VoucherId"]), out var g) ? g : (Guid?)null;
                var discount = Convert.ToDecimal(r["Discount"]);

                switch (type)
                {
                    case "SHOP": shop = new("SHOP", vid, discount); break;
                    case "SYSTEM": system = new("SYSTEM", vid, discount); break;
                    case "SHIPPING": shipping = new("SHIPPING", vid, discount); break;
                }
            }
            return (ErrorOr<ApplyManyResult>)new ApplyManyResult(shop, system, shipping, total);
        });
    }


    public Task<ErrorOr<Success>> ConfirmUsage(Guid voucherId, Guid userId)
        => DBMA.ExecStoreAsync("usp_Voucher_ConfirmUsage", new { VoucherId = voucherId, UserId = userId })
               .ContinueWith(t => t.Result.IsError ? (ErrorOr<Success>)t.Result.Errors : (ErrorOr<Success>)ErrorOr.Result.Success);

    public Task<ErrorOr<List<LookupVm>>> GetCombobox()
        => DBMA.GetListAsync<LookupVm>("usp_Voucher_GetCombobox", new { });


    internal sealed class VoucherRaw
    {
        public string Id { get; set; } = default!;
        public string? Code { get; set; }
        public string VoucherType { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string OwnerType { get; set; } = default!;
        public string? ShopId { get; set; }
        public string DiscountType { get; set; } = default!;
        public decimal DiscountValue { get; set; }
        public decimal? MaxDiscount { get; set; }
        public decimal MinOrderAmount { get; set; }
        public int? TotalQuota { get; set; }
        public int? PerUserQuota { get; set; }
        public string Visibility { get; set; } = default!;
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string Status { get; set; } = default!;
        public string CreatedBy { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

}
