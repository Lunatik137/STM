using BSS;
using BSSA.Common.Data;
using NPOI.SS.Formula.Functions;
using STM.Application.Common.Repositories;
using STM.Domain.Common;

namespace STM.Infrastructure.Repositories.Common;

public abstract class BaseRepository
{
    protected readonly DBMA dbm;

    protected BaseRepository(DBMA dbm)
    {
        this.dbm = dbm;
    }
}


public abstract class RepositoryBase<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
{
    protected readonly DBMA dbm;
    protected readonly string tableName;

    protected RepositoryBase(DBMA dbm, string tableName)
    {
        this.dbm = dbm;
        this.tableName = tableName;
    }

    public Task DeleteAsync(List<TId> id, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => DBM.BulkDelete( id.Select(x => new { Id = x }).ToList().ToDataTable(), tableName));
    }

    public Task GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpsertAsync(List<TEntity> entity, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => DBM.BulkMerge( entity.ToDataTable(), tableName));
    }
}
