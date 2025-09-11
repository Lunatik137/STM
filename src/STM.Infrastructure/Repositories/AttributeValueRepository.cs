using BSS;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class AttributeValueRepository(DBM dbm) :
    RepositoryBase<AttributeValue, Guid>(dbm, "attribute_values"),
    IAttributeValueRepository
{
}
