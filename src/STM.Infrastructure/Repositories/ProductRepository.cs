using BSS;
using BSSA.Common.Data;
using ErrorOr;
using MailKit.Search;
using NPOI.SS.UserModel;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductRepository(DBM dbm) :
    RepositoryBase<Product, Guid>(dbm, "products"),
    IProductRepository
{
    public Task<ErrorOr<int>> CountAll(string? searchText)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_Product_CountAll", new { Name = searchText });
    }

    public async Task<ErrorOr<Product>> FindById(string v)
    {
        var result = await DBMA.GetListAsync<Product>(
             "usp_Product_GetAll",
             new
             {
                 PageNumber = 1,
                 PageSize = 1,
                 Name = ""
             }
         );
        if (result.IsError) return result.Errors;
        return result.Value.FirstOrDefault(p => p.Id.ToString() == v)!;
    }

    public Task<ErrorOr<List<Product>>> GetAll(int pageSize, int pageNumber, string? searchText)
    {
        return DBMA.GetListAsync<Product>(
             "usp_Product_GetAll",
             new
             {
                 PageNumber = pageNumber,
                 PageSize = pageSize,
                 Name = searchText
             }
         );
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
