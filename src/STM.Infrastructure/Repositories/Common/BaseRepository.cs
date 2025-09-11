using BSS;
using NPOI.SS.Formula.Functions;
using STM.Application.Common.Repositories;
using STM.Domain.Common;

namespace STM.Infrastructure.Repositories.Common;

public abstract class BaseRepository
{
    protected readonly DBM dbm;

    protected BaseRepository(DBM dbm)
    {
        this.dbm = dbm;
    }
}


public abstract class RepositoryBase<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
{
    protected readonly DBM dbm;
    protected readonly string tableName;

    protected RepositoryBase(DBM dbm, string tableName)
    {
        this.dbm = dbm;
        this.tableName = tableName;
    }

    public Task DeleteAsync(List<TId> id, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => DBM.ZBulkDelete(dbm, id.Select(x => new { Id = x }).ToList().ToDataTable(), tableName));
    }

    public Task GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpsertAsync(List<TEntity> entity, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => DBM.BulkMerge(dbm, entity.ToDataTable(), tableName));
    }
}
