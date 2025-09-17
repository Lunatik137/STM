using ErrorOr;
using STM.Application.Common.Contracts;

namespace STM.Application.Common.Repositories;

public interface IAttributeRepository : IRepository<Domain.Entities.Attribute, Guid>
{
    Task<ErrorOr<List<Domain.Entities.Attribute>>> GetAllAsync(int pageNumber, int pageSize, string? searchText, Guid? productCategoryId = null);
    Task<ErrorOr<int>> CountAllAsync(string? searchText, Guid? productCategoryId = null);
    Task<ErrorOr<Domain.Entities.Attribute?>> GetByIdAsync(Guid id);
    Task<ErrorOr<Success>> CreateAsync(Domain.Entities.Attribute attribute);
    Task<ErrorOr<Success>> UpdateAsync(Domain.Entities.Attribute attribute);
    Task<ErrorOr<Success>> DeleteAsync(Guid id, string lastUpdatedBy);
    Task<ErrorOr<List<LookupVm>>> GetComboboxAsync();
}
