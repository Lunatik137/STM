using BSS;
using BSSA.Common.Data;
using ErrorOr;
using MailKit.Search;
using NPOI.POIFS.Properties;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductCategoryRepository(DBMA dbm) :
    RepositoryBase<ProductCategory, Guid>(dbm, "product_categories"),
    IProductCategoryRepository
{
    public string Upsert(ProductCategory productCategory)
    {
        return UpsertRange([productCategory]);
    }

    public string UpsertRange(List<ProductCategory> productCategories)
    {
        return DBM.BulkMerge( productCategories.ToDataTable(), "product_categories");
    }

    public Task<ErrorOr<List<ProductCategory>>> GetAll(int pageNumber, int pageSize, string? searchText, int? level, Guid? parentId)
    {
        return DBMA.GetListAsync<ProductCategory>(
            "usp_ProductCategory_GetAll",
            new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Name = searchText,
                Level = level,
                ParentId = parentId
            }
        );
    }

    public Task<ErrorOr<int>> CountAll(string? searchText, int? level, Guid? parentId)
    {
        return DBMA.ExecStoreScalarAsync<int>(
            "usp_ProductCategory_CountAll",
            new { Name = searchText, Level = level, ParentId = parentId }
        );
    }

    public Task<ErrorOr<ProductCategory?>> GetById(Guid id)
    {
        return DBMA.GetOneAsync<ProductCategory>(
            "usp_ProductCategory_GetById",
            new { Id = id }
        );
    }

    public Task Create(ProductCategory category)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_Create", category);
    }

    public Task Update(ProductCategory category)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_Update", category);
    }

    public Task Delete(Guid id, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_Delete", new
        {
            Id = id,
            LastUpdatedBy = lastUpdatedBy
        });
    }

    public async Task<ErrorOr<List<LookupVm>>> GetCombobox()
    {
        var result = await DBMA.GetListAsync<ProductCategory>("usp_ProductCategory_GetCombobox");
        if (result.IsError)
            return result.Errors;

        var lookupList = result.Value
            .Select(c => new LookupVm(c.Id.ToString(), c.Name))
            .ToList();

        return lookupList;
    }


    public Task<ErrorOr<List<ProductCategory>>> GetListParent(string? name)
    {
        return DBMA.GetListAsync<ProductCategory>(
            "usp_ProductCategory_GetListParent",
            new { Name = name }
        );
    }
    public Task<ErrorOr<List<ProductCategory>>> GetTree(int pageNumber, int pageSize)
    {
        return DBMA.GetListAsync<ProductCategory>(
            "usp_ProductCategory_GetTree", new
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            }
        );
    }

}
