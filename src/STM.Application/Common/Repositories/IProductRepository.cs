using ErrorOr;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductRepository : IRepository<Product, Guid>
{
    Task<ErrorOr<int>> CountAll(string? searchText, int status, string? categoryId, int? stockFilter, int? content_quality, int? issue, int? isDeleted);
    Task<ErrorOr<Product>> FindById(string v, Guid? UserID);
    Task<ErrorOr<Product?>> GetByIdAsync(Guid id);
    Task<ErrorOr<List<Product>>> GetAll(int pageNumber, int pageSize, string? searchText,
        string? categoryId, //string? location, int? minPrice, int? maxPrice,
        string? sortBy, string? order, int status, int? stockFilter, int? content_quality, int? issue, int? isDeleted);
    Task<IEnumerable<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
    Task<ErrorOr<string>> Upsert(Product newProduct);

    Task<ErrorOr<string>> Upsert(List<Product> products);

    Task<ErrorOr<List<ProductComment>>> GetAllCommentOfProduct(string productId, int p, int pageSize, int? ratingStar, int? commentType, Guid? UserID);
    Task<ErrorOr<List<Product>>> GetRelatedItems(Guid? category_Id, Guid? shopId, int p, int pageSize);
}
