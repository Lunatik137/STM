using BSS;
using BSSA.Common.Data;
using ErrorOr;
using MailKit.Search;
using NPOI.SS.UserModel;
using StackExchange.Redis;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using System.Globalization;

namespace STM.Infrastructure.Repositories;

public class ProductRepository(DBMA dbm) :
    RepositoryBase<Product, Guid>(dbm, "products"),
    IProductRepository
{
    public Task<ErrorOr<int>> CountAll(string? searchText, int status, string? categoryId, int? stockFilter, int? content_quanlity, int? issue, int? isDeleted)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_Product_CountAll", new { Name = searchText, Status = status, Category_Id = categoryId, StockFilter = stockFilter, Content_quanlity = content_quanlity, Issue = issue, IsDeleted = isDeleted });
    }

    public async Task<ErrorOr<Product>> FindById(string v, Guid? UserID)
    {
        var result = await DBMA.GetOneAsync<Product>(
             "usp_Product_GetById",
             new
             {
                 Id = v,
                 UserID = UserID
             }
         );
        if (result.IsError) return result.Errors;
        return result.Value!;
    }

    public Task<ErrorOr<List<Product>>> GetAll(int pageNumber, int pageSize, string? searchText,
        string? categoryId, //string? location, int? minPrice, int? maxPrice,
        string? sortBy, string? order, int status, int? stockFilter, int? content_quanlity, int? issue, int? isDeleted)
    {
        if (order != null)
        {
            if (order.ToLower() != "asc" && order.ToLower() != "desc")
            {
                order = "asc";
            }
            //nếu order có đươc truyền thì sortBy phải là giá tiền
            if (order!.ToLower() == "asc" || order!.ToLower() == "desc")
            {
                sortBy = "price";
            }
        }


        return DBMA.GetListAsync<Product>(
             "usp_Product_GetAll",
             new
             {
                 PageNumber = pageNumber,
                 PageSize = pageSize,
                 Name = searchText,
                 Category_Id = categoryId,
                 //Location = location,
                 //MinPrice = minPrice,
                 //MaxPrice = maxPrice,
                 SortBy = sortBy,
                 Order = order,
                 Status = status,
                 StockFilter = stockFilter,
                 Content_quanlity = content_quanlity,
                 Issue = issue,
                 IsDeleted = isDeleted

             }
         );
    }



    public Task<ErrorOr<Product?>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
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

        var result = await dbm.BulkMergeAsync(products.ToDataTable(), "products");
        if (result.IsError) return result.Errors;
        return "";
    }

    public Task<ErrorOr<List<ProductComment>>> GetAllCommentOfProduct(string productId, int p, int pageSize, int? ratingStar, int? commentType, Guid? UserID)
    {
        return DBMA.GetListAsync<ProductComment>(
              "usp_ProductComment_GetAll",
              new
              {
                  ProductId = productId,
                  PageNumber = p,
                  PageSize = pageSize,
                  RatingStar = ratingStar,
                  CommentType = commentType,
                  UserID = UserID
              }
          );
    }

    public Task<ErrorOr<List<Product>>> GetRelatedItems(Guid? category_Id, Guid? shopId, int p, int pageSize)
    {
        return DBMA.GetListAsync<Product>(
             "usp_Product_GetRelatedItems",
             new
             {
                 CategoryId = category_Id,
                 ShopId = shopId,
                 PageNumber = p,
                 PageSize = pageSize
             }
         );
    }
}
