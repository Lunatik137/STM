using BSSA.Common.Data;
using BSS;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductRepository(DBM dbm) :
    RepositoryBase<Product, Guid>(dbm, "products"),
    IProductRepository
{
    public async Task<ErrorOr<Product>> FindById(string v)
    {
        var result = await DBMA.GetListAsync<Product>("usp_Product_GetAll");
        if(result.IsError) return result.Errors;
        return result.Value.FirstOrDefault(p => p.Id.ToString() == v)!;
    }

    public Task<IEnumerable<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch)
    {
        throw new NotImplementedException();
    }

    public async Task<ErrorOr<string>> Upsert(Product product)
    {
        return await Upsert([product]);
    }

    public async Task<ErrorOr<string>> Upsert(List<Product> products)
    {

        var result = await DBMA.BulkMergeAsync(products.ToDataTable(), "products");
        return "";
    }


    
}
