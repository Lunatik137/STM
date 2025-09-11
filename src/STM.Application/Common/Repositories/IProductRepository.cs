using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductRepository : IRepository<Product, Guid>
{
    Task<IEnumerable<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
}
