using ErrorOr;
using STM.Application.Contracts.Product;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IProductAttributeRepository
{
    Task<ErrorOr<string>> AddRangeAsync(List<ProductAttribute> productAttributes);
    Task<ErrorOr<string>> DeleteByProductId(Guid id);
    Task<ErrorOr<List<ProductAttribute>>> GetByProductId(Guid id);
}
