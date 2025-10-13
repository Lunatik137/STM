using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Contracts.Voucher;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IVoucherRepository
{
    Task<ErrorOr<Voucher?>> GetByCodeAsync(string code);
    Task<ErrorOr<int>> GetVoucherUsedByUserAsync(Guid voucherId, Guid userId);
    Task<ErrorOr<int>> GetVoucherTotalUsedAsync(Guid voucherId);
    Task<ErrorOr<bool>> ExistsAsync(Guid id);
    Task<ErrorOr<List<Voucher>>> GetAll(string? ownerType, Guid? shopId, string? voucherType,
    int pageNumber, int pageSize, string? searchText, string? status);
    Task<ErrorOr<int>> CountAll(string? ownerType, Guid? shopId, string? voucherType, string? searchText, string? status);
    Task<ErrorOr<Voucher?>> GetById(Guid id);
    Task Create(Voucher row);
    Task<ErrorOr<Success>> UpdateAsync(UpdateVoucherRequest req, Guid updatedBy);
    Task Delete(Guid id, string lastUpdatedBy);

    // Ví voucher / Áp dụng
    Task<ErrorOr<Success>> Claim(Guid voucherId, Guid userId);
    Task<ErrorOr<(Guid voucherId, string voucherType, decimal discount)>> ApplyByOrder(Guid orderId, Guid? voucherId, string? code);
    public Task<ErrorOr<ApplyManyResult>> ApplyManyByOrderIdsAsync(
    Guid orderId, Guid? shopVoucherId, Guid? systemVoucherId, Guid? shippingVoucherId);

    Task<ErrorOr<Success>> ConfirmUsage(Guid voucherId, Guid userId);

    Task<ErrorOr<List<LookupVm>>> GetCombobox(); // optional
}
