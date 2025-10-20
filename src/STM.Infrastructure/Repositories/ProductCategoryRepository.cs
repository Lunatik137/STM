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
    public async Task<ErrorOr<string>> Upsert(ProductCategory productCategory)
    {
        return await Upsert([productCategory]);
    }

    public async Task<ErrorOr<string>> Upsert(List<ProductCategory> productCategories)
    {

        var result = await dbm.BulkMergeAsync(productCategories.ToDataTable(), "product_categories");
        if (result.IsError) return result.Errors;
        return "";
    }

    public Task<ErrorOr<List<ProductCategory>>> GetAll(string? searchText, int? level, Guid? parentId)
    {
        return DBMA.GetListAsync<ProductCategory>(
            "usp_ProductCategory_GetAll",
            new
            {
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

    public async Task<ErrorOr<ProductCategory?>> GetById(Guid id)
    {
        var result = await DBMA.GetOneAsync<ProductCategory>(
            "usp_ProductCategory_GetById",
            new { Id = id }
        );
        if (result.IsError) return result.Errors;
        return result.Value;
    }

    public async Task<ErrorOr<List<ProductCategory>>> GetLeafCategories(Guid parentId)
    {
        var allCategories = new List<ProductCategory>();
        var queue = new Queue<Guid>();
        queue.Enqueue(parentId);

        while (queue.Count > 0)
        {
            var currentParentId = queue.Dequeue();

            // Lấy tất cả con trực tiếp của currentParentId
            var children = await DBMA.GetListAsync<ProductCategory>(
                "usp_ProductCategory_GetByParentId",
                new { ParentId = currentParentId }
            );

            if (children.IsError)
                return children.Errors;

            // Nếu có con → thêm toàn bộ con vào danh sách & đưa vào hàng đợi để tìm cháu
            if (children.Value != null && children.Value.Count > 0)
            {
                foreach (var child in children.Value)
                {
                    // thêm B, C, D, E, F đều vào đây
                    if (!allCategories.Any(x => x.Id == child.Id))
                        allCategories.Add(child);

                    // enqueue để duyệt cháu
                    queue.Enqueue(child.Id);
                }
            }
        }

        return allCategories;
    }

    public Task Create(ProductCategory category)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_Create", category);
    }

    public Task Update(ProductCategory category)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_Update", category);
    }

    public Task DeleteMany(List<Guid> ids, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_ProductCategory_DeleteMany", new
        {
            Ids = string.Join(",", ids),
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
