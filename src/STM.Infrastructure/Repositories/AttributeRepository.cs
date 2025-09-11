using BSS;
using STM.Application.Common.Repositories;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class AttributeRepository(DBM dbm) :
    RepositoryBase<Domain.Entities.Attribute, Guid>(dbm, "attributes"),
    IAttributeRepository
{
}
