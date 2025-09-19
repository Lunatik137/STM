using BSS;
using BSSA.Common.Data;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Common;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using ZiggyCreatures.Caching.Fusion;

namespace STM.Infrastructure.Repositories;

public class CachedFunctionRepository : IFunctionRepository
{
    private readonly IFusionCache _cache;
    private readonly IFunctionRepository _functionRepository;

    public CachedFunctionRepository(
        IFusionCache cache,
        [FromKeyedServices("original")] IFunctionRepository functionRepository)
    {
        _cache = cache;
        _functionRepository = functionRepository;
    }

    public string GetAll(out List<Function> functions)
    {
        var (msg, data) = _cache.GetOrSet<CacheObject<List<Function>>>(
            $"{CacheKey.Function}",
            (ctx, _) =>
            {
                var msg = _functionRepository.GetAll(out var functions);
                if (string.IsNullOrEmpty(msg)) return new CacheObject<List<Function>>(string.Empty, functions);

                ctx.Options.Duration = TimeSpan.FromSeconds(30);
                return new CacheObject<List<Function>>(msg, functions);
            });

        functions = data;
        return msg;
    }

    public string GetUserFunctions(string userId, out List<Function> functions)
    {
        var (msg, data) = _cache.GetOrSet<CacheObject<List<Function>>>(
            $"{CacheKey.User}:{userId}:{CacheKey.Function}",
            (ctx, _) =>
            {
                var msg = _functionRepository.GetUserFunctions(userId, out var functions);
                if (string.IsNullOrEmpty(msg)) return new CacheObject<List<Function>>(string.Empty, functions);

                ctx.Options.Duration = TimeSpan.FromSeconds(15);
                return new CacheObject<List<Function>>(msg, functions);
            },
            new FusionCacheEntryOptions
            {
                Duration = TimeSpan.FromSeconds(30)
            });

        functions = data;
        return msg;
    }

    public string GetRoleFunctions(string roleId, out List<Function> functions)
    {
        var (msg, data) = _cache.GetOrSet<CacheObject<List<Function>>>(
            $"{CacheKey.Role}:{roleId}:{CacheKey.Function}",
            (ctx, _) =>
            {
                var msg = _functionRepository.GetRoleFunctions(roleId, out var functions);
                if (string.IsNullOrEmpty(msg)) return new CacheObject<List<Function>>(string.Empty, functions);

                ctx.Options.Duration = TimeSpan.FromSeconds(15);
                return new CacheObject<List<Function>>(msg, functions);
            },
            new FusionCacheEntryOptions
            {
                Duration = TimeSpan.FromSeconds(60)
            });

        functions = data;
        return msg;
    }

    public string GetAllCategories(out List<FunctionCategory> categories)
    {
        var (msg, data) = _cache.GetOrSet<CacheObject<List<FunctionCategory>>>(
            $"{CacheKey.FunctionCategory}",
            (ctx, _) =>
            {
                var msg = _functionRepository.GetAllCategories(out var categories);
                if (string.IsNullOrEmpty(msg)) return new CacheObject<List<FunctionCategory>>(string.Empty, categories);

                ctx.Options.Duration = TimeSpan.FromSeconds(30);
                return new CacheObject<List<FunctionCategory>>(msg, categories);
            });

        categories = data;
        return msg;
    }
}

public class FunctionRepository(DBMA dbm) : BaseRepository(dbm), IFunctionRepository
{
    public string GetAll(out List<Function> functions)
    {
        return DBM_RO.GetList("usp_Function_GetAll", out functions);
    }

    public string GetUserFunctions(string userId, out List<Function> functions)
    {
        return DBM_RO.GetList("usp_Function_GetByUserId", new { UserId = userId }, out functions);
    }

    public string GetRoleFunctions(string roleId, out List<Function> functions)
    {
        return DBM_RO.GetList("usp_Function_GetByRoleId", new { RoleId = roleId }, out functions);
    }

    public string GetAllCategories(out List<FunctionCategory> categories)
    {
        return DBM_RO.GetList("usp_Category_GetAll", out categories);
    }
}
