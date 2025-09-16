using ErrorOr;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductAttributeRepository
{
    Task<ErrorOr<string>> AddRangeAsync(List<ProductAttribute> productAttributes);
    Task<ErrorOr<string>> DeleteByProductId(Guid id);
}
