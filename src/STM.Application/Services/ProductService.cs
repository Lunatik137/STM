using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }

    public Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }
}
