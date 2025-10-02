using ErrorOr;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductRepository : IRepository<Product, Guid>
{
    Task<ErrorOr<int>> CountAll(string? searchText, int status);
    Task<ErrorOr<Product>> FindById(string v);
    Task<ErrorOr<Product?>> GetByIdAsync(Guid id);
    Task<ErrorOr<List<Product>>> GetAll(int pageNumber, int pageSize, string? searchText,
        //Guid? categoryId, string? location, int? minPrice, int? maxPrice,
        string? sortBy, string? order, int status);
    Task<IEnumerable<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
    Task<ErrorOr<string>> Upsert(Product newProduct);

    Task<ErrorOr<string>> Upsert(List<Product> products);
}
