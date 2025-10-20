using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductCategoryRepository : IRepository<ProductCategory, Guid>
{
    Task<ErrorOr<List<ProductCategory>>> GetAll(string? searchText, int? level, Guid? parentId);
    Task<ErrorOr<int>> CountAll(string? searchText, int? level, Guid? parentId);
    Task<ErrorOr<ProductCategory?>> GetById(Guid id);
    Task<ErrorOr<List<ProductCategory>>> GetLeafCategories(Guid parentId);
    Task Create(ProductCategory category);
    Task Update(ProductCategory category);
    Task DeleteMany(List<Guid> ids, string lastUpdatedBy);
    Task<ErrorOr<List<LookupVm>>> GetCombobox();
    Task<ErrorOr<List<ProductCategory>>> GetListParent(string? name);
    Task<ErrorOr<List<ProductCategory>>> GetTree(int pageNumber, int pageSize);
    Task<ErrorOr<string>> Upsert(ProductCategory newProductCategory);
    Task<ErrorOr<string>> Upsert(List<ProductCategory> productCategories);
}
