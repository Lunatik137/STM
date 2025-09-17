using ErrorOr;

namespace STM.Application.Common.Repositories;

public interface IAttributeRepository
{
    public Task<ErrorOr<bool>> Exists(Guid id);
}
