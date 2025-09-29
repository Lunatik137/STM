using ErrorOr;
using STM.Application.Contracts.Banner;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IBannerRepository
{
    Task<ErrorOr<List<Banner>>> GetAll(int pageNumber, int pageSize, string? searchText, bool? isActive);
    Task<ErrorOr<int>> CountAll(string? searchText, bool? isActive);
    Task<ErrorOr<Banner?>> GetById(Guid id);

    Task Create(Banner banner);
    Task Update(Banner banner);
    Task Delete(Guid id, string lastUpdatedBy);

    Task<ErrorOr<List<Banner>>> GetActiveForClient(DateTime? now, int? limit);
}
