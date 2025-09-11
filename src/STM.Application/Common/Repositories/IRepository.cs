using STM.Domain.Common;

namespace STM.Application.Common.Repositories;

public interface IRepository<TEntity, TId> where TEntity : Entity<TId>
{
    Task GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task UpsertAsync(List<TEntity> entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(List<TId> id, CancellationToken cancellationToken = default);
}
