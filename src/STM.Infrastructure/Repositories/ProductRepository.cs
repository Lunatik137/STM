using BSS;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Product;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductRepository(DBM dbm) :
    RepositoryBase<Product, Guid>(dbm, "products"),
    IProductRepository
{
    public Task<IEnumerable<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch)
    {
        throw new NotImplementedException();
    }
}
