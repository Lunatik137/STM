using BSS;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductCategoryRepository(DBM dbm) :
    RepositoryBase<ProductCategory, Guid>(dbm, "product_categories"),
    IProductCategoryRepository
{
}
