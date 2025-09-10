using BSS;

namespace STM.Infrastructure.Repositories.Common;

public abstract class BaseRepository
{
    protected readonly DBM dbm;

    protected BaseRepository(DBM dbm)
    {
        this.dbm = dbm;
    }
}
