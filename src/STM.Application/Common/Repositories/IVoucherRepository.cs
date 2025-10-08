using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Contracts.Voucher;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IVoucherRepository
{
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
    Task<ErrorOr<(Guid voucherId, string voucherType, decimal discount)>> Apply(
    Guid? voucherId, string? code, Guid? shopId, Guid userId, decimal orderAmount, decimal eligibleAmount);

    Task<ErrorOr<ApplyManyResult>> ApplyManyAsync(
    Guid? shopId, Guid userId, decimal orderAmount, decimal itemsEligible, decimal shippingEligible,
    string? shopCode, string? systemCode, string? shippingCode);
    Task<ErrorOr<Success>> ConfirmUsage(Guid voucherId, Guid userId);

    Task<ErrorOr<List<LookupVm>>> GetCombobox(); // optional
}
