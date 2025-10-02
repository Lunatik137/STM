using ErrorOr;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IAddressRepository
{
    Task<ErrorOr<Address?>> GetDefaultByUserAsync(Guid userId);
    Task<ErrorOr<List<Address>>> GetAllByUserAsync(Guid userId);
    Task<ErrorOr<Address?>> GetByIdAsync(Guid id);
    Task CreateAsync(Address a);
    Task UpdateAsync(Address a);
    Task DeleteAsync(Guid id);
}
