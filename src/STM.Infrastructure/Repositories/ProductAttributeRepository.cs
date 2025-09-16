using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories;

public class ProductAttributeRepository(DBM dbm) : BaseRepository(dbm), IProductAttributeRepository
{
    
        public async Task<ErrorOr<string>> AddRangeAsync(List<ProductAttribute> productAttributes)
        {
            var result = await DBMA.BulkMergeAsync(productAttributes.ToDataTable(), "product_attributes");
            if(result.IsError) return result.Errors;
            return "";
        }

    public async Task<ErrorOr<string>> DeleteByProductId(Guid id)
    {
        var result = await DBMA.ExecStoreAsync("usp_ProductAttribute_DeleteByProductId", new { _ProductId = id });
        if(result.IsError) return result.Errors;
        return "";   
    }
}
