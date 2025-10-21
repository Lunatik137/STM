using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Voucher;
using STM.Domain.Constant;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IVoucherService
{
    Task<ErrorOr<PaginatedListWithPermissions<VoucherVm>>> GetAll(GetAllVoucherRequest request);
    Task<ErrorOr<(VoucherDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetVoucherDetailRequest request);
    Task<ErrorOr<Success>> AdminCreate(AdminCreateVoucherRequest r);
    Task<ErrorOr<Success>> ShopCreate(ShopCreateVoucherRequest r);
    Task<ErrorOr<Success>> Update(UpdateVoucherRequest r, CancellationToken ct = default);
    Task<ErrorOr<Success>> Delete(Guid id);

    // ví / áp dụng
    Task<ErrorOr<Success>> Claim(Guid voucherId);
    Task<ErrorOr<(Guid voucherId, string voucherType, decimal discount)>> ApplyByOrder(Guid orderId, Guid? voucherId, string? code);
    public Task<ErrorOr<ApplyManyResult>> ApplyManyByOrderIds(
    Guid orderId, Guid? shopVoucherId, Guid? systemVoucherId, Guid? shippingVoucherId);
    Task<ErrorOr<Success>> ConfirmUsage(Guid voucherId);
}

public class VoucherService : IVoucherService
{
    private readonly IVoucherRepository _repo;
    private readonly IRoleService _roleService;
    private readonly IUser _user;

    public VoucherService(IVoucherRepository repo, IRoleService roleService, IUser user)
    {
        _repo = repo;
        _roleService = roleService;
        _user = user;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<VoucherVm>>> GetAll(GetAllVoucherRequest r)
    {
        Guid? shopId = string.IsNullOrWhiteSpace(r.ShopId) ? null : Guid.Parse(r.ShopId);
        var items = await _repo.GetAll(r.OwnerType, shopId, r.VoucherType,
                               r.PageNumber, r.PageSize, r.SearchText, r.Status);
        if (items.IsError) return items.Errors;

        var count = await _repo.CountAll(r.OwnerType, shopId, r.VoucherType, r.SearchText, r.Status);
        if (count.IsError) return count.Errors;

        var buttonShow = new Dictionary<string, bool>
        {
            { ButtonShow.IsVisitTab, _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsVisitTab, out var v).Length <= 0 && v },
            { ButtonShow.IsCreate,   _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsCreate,   out var c).Length <= 0 && c },
            { ButtonShow.IsUpdate,   _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsUpdate,   out var u).Length <= 0 && u },
            { ButtonShow.IsDelete,   _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsDelete,   out var d).Length <= 0 && d },
            { ButtonShow.IsDetail,   _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsDetail,   out var t).Length <= 0 && t },
        };

        var vm = items.Value.Select(x => new VoucherVm(
    x.Id, x.Code, x.VoucherType,              
    x.Name, x.OwnerType, x.ShopId,
    x.DiscountType, x.DiscountValue, x.MaxDiscount, x.MinOrderAmount,
    x.TotalQuota, x.PerUserQuota, x.Visibility,
    x.StartAt, x.EndAt, x.Status)).ToList();

        return new PaginatedListWithPermissions<VoucherVm>(count.Value, vm, buttonShow);
    }

    public async Task<ErrorOr<(VoucherDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetVoucherDetailRequest request)
    {
        var got = await _repo.GetById(request.Id);
        if (got.IsError) return got.Errors;
        if (got.Value is null) return Error.NotFound(description:"Không tìm thấy voucher");

        var e = got.Value;
        var vm = new VoucherDetailVm(
            e.Id, e.Code, e.VoucherType, e.Name, e.OwnerType, e.ShopId, e.DiscountType, e.DiscountValue, e.MaxDiscount,
            e.MinOrderAmount, e.TotalQuota, e.PerUserQuota, e.Visibility, e.StartAt, e.EndAt, e.Status);

        var buttonShow = new Dictionary<string, bool>
        {
            { ButtonShow.IsDetail, _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsDetail, out var det).Length <= 0 && det },
            { ButtonShow.IsUpdate, _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsUpdate, out var upd).Length <= 0 && upd },
            { ButtonShow.IsDelete, _roleService.HasFunction(_user.Id!, Category.Voucher, ButtonShow.IsDelete, out var del).Length <= 0 && del },
        };

        return (vm, buttonShow);
    }

    public async Task<ErrorOr<Success>> AdminCreate(AdminCreateVoucherRequest r)
    {
        var entity = new Voucher
        {
            Id = Guid.CreateVersion7(),
            Code = r.Code,
            VoucherType = r.VoucherType,
            Name = r.Name,
            OwnerType = "PLATFORM",
            DiscountType = r.DiscountType,
            DiscountValue = r.DiscountValue,
            MaxDiscount = r.MaxDiscount,
            MinOrderAmount = r.MinOrderAmount,
            TotalQuota = r.TotalQuota,
            PerUserQuota = r.PerUserQuota,
            Visibility = r.Visibility,
            StartAt = r.StartAt,
            EndAt = r.EndAt,
            Status = null,
            CreatedBy = _user.Id,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedBy = _user.Id,
            LastUpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _repo.Create(entity);
        return Result.Success;
    }
    public async Task<ErrorOr<Success>> ShopCreate(ShopCreateVoucherRequest r)
    {
        var entity = new Voucher
        {
            Id = Guid.CreateVersion7(),
            Code = r.Code,
            Name = r.Name,
            OwnerType = "SHOP",
            ShopId = string.IsNullOrWhiteSpace(r.ShopId) ? null : Guid.Parse(r.ShopId),
            DiscountType = r.DiscountType,
            DiscountValue = r.DiscountValue,
            MaxDiscount = r.MaxDiscount,
            MinOrderAmount = r.MinOrderAmount,
            TotalQuota = r.TotalQuota,
            PerUserQuota = r.PerUserQuota,
            Visibility = r.Visibility,
            StartAt = r.StartAt,
            EndAt = r.EndAt,
            Status = null,
            CreatedBy = _user.Id,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedBy = _user.Id,
            LastUpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _repo.Create(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Update(UpdateVoucherRequest r, CancellationToken ct = default)
    {
        var uid = Guid.Parse(_user.Id!);
        return await _repo.UpdateAsync(r, uid);
    }

    public async Task<ErrorOr<Success>> Delete(Guid id)
    {
        await _repo.Delete(id, _user.Id!);
        return Result.Success;
    }

    public Task<ErrorOr<Success>> Claim(Guid voucherId) => _repo.Claim(voucherId, Guid.Parse(_user.Id!));

    public Task<ErrorOr<(Guid voucherId, string voucherType, decimal discount)>> ApplyByOrder(Guid orderId, Guid? voucherId, string? code)
        => _repo.ApplyByOrder(orderId, voucherId, code);

    public Task<ErrorOr<ApplyManyResult>> ApplyManyByOrderIds(
    Guid orderId, Guid? shopVoucherId, Guid? systemVoucherId, Guid? shippingVoucherId)
    {
        return _repo.ApplyManyByOrderIdsAsync(orderId, shopVoucherId, systemVoucherId, shippingVoucherId);
    }

    public Task<ErrorOr<Success>> ConfirmUsage(Guid voucherId)
        => _repo.ConfirmUsage(voucherId, Guid.Parse(_user.Id!));
}
