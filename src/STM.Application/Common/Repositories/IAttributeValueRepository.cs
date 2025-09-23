using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories
{
    public interface IAttributeValueRepository
    {
        Task<ErrorOr<int>> CountAll(Guid? id, string? searchText);
        Task Create(AttributeValue attributeval);
        Task Delete(Guid id, string lastUpdatedBy);
        Task<ErrorOr<List<AttributeValue>>> GetAll(Guid? id, int pageNumber, int pageSize, string? searchText);
        Task<ErrorOr<AttributeValue?>> GetById(Guid id);
        Task Update(AttributeValue attributeval);
        Task<ErrorOr<string>> Upsert(AttributeValue attributeValue);
        Task<ErrorOr<string>> Upsert(IEnumerable<AttributeValue> attributeValues);
        Task<ErrorOr<Success>> UpsertForUpdate(IEnumerable<AttributeValue> rows, CancellationToken ct = default);
        Task<ErrorOr<List<LookupVm>>> GetCombobox(Guid? attributeId = null);

    }
}
