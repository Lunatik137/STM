using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Infrastructure.Repositories;

public class BannerRepository() : IBannerRepository
{
    public Task<ErrorOr<List<Banner>>> GetAll(int pageNumber, int pageSize, string? searchText, bool? isActive)
        => DBMA.GetListAsync<Banner>(
            "usp_Banner_GetAll",
            new
            {
                SearchText = searchText,
                IsActiveNullable = isActive.HasValue ? (isActive.Value ? 1 : 0) : (int?)null,
                PageNumber = pageNumber,
                PageSize = pageSize
            });

    public Task<ErrorOr<int>> CountAll(string? searchText, bool? isActive)
        => DBMA.ExecStoreScalarAsync<int>(
            "usp_Banner_CountAll",
            new
            {
                SearchText = searchText,
                IsActiveNullable = isActive.HasValue ? (isActive.Value ? 1 : 0) : (int?)null
            });

    public Task<ErrorOr<Banner?>> GetById(Guid id)
        => DBMA.GetOneAsync<Banner>("usp_Banner_GetById", new { Id = id });

    public Task<ErrorOr<List<Banner>>> GetActiveForClient(DateTime? now, int? limit)
        => DBMA.GetListAsync<Banner>(
            "usp_Banner_GetActiveForClient",
            new { Now = now, Limit = limit });

    public Task Create(Banner banner)
        => DBMA.ExecStoreAsync("usp_Banner_Create", banner);

    public Task Update(Banner banner)
        => DBMA.ExecStoreAsync("usp_Banner_Update", banner);

    public Task Delete(Guid id, string lastUpdatedBy)
        => DBMA.ExecStoreAsync("usp_Banner_Delete", new { Id = id, LastUpdatedBy = lastUpdatedBy });

}
