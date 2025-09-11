using BSS;
using STM.Application.Common.Repositories;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class ProductAttributeRepository(DBM dbm) : BaseRepository(dbm), IProductAttributeRepository
{
}
