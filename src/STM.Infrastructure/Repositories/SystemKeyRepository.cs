using BSS;
using BSSA.Common.Data;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Common;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using ZiggyCreatures.Caching.Fusion;

namespace STM.Infrastructure.Repositories;

public class CachedSystemKeyRepository : ISystemKeyRepository
{
    private readonly IFusionCache _cache;
    private readonly ISystemKeyRepository _repository;

    public CachedSystemKeyRepository(
        IFusionCache cache,
        [FromKeyedServices("original")] ISystemKeyRepository repository)
    {
        _cache = cache;
        _repository = repository;
    }

    public string GetAllSystemKey(out List<SystemKey> list)
    {
        var (msg, keys) = _cache.GetOrSet<CacheObject<List<SystemKey>>>(
            key: $"{CacheKey.SystemKey}",
            factory: (ctx, _) =>
            {
                var msg = _repository.GetAllSystemKey(out var systemKeys);
                if (string.IsNullOrEmpty(msg)) return new CacheObject<List<SystemKey>>(string.Empty, systemKeys);

                ctx.Options.Duration = TimeSpan.FromSeconds(30);
                return new CacheObject<List<SystemKey>>(msg, systemKeys);
            });

        list = keys;
        return msg;
    }
}

public class SystemKeyRepository(DBMA dbm) : BaseRepository(dbm), ISystemKeyRepository
{
    public string GetAllSystemKey(out List<SystemKey> list)
    {
        return DBM_RO.GetList("usp_SystemKey_GetAll", out list);
    }
}
