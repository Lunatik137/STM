using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories;

public class BrandRepository() : IBrandRepository
{
    public Task<ErrorOr<List<Brand>>> GetAll(int pageNumber, int pageSize, string? searchText, bool? isActive, DateTime? from, DateTime? to)
        => DBMA.GetListAsync<Brand>("usp_Brand_GetAll", new
        {
            SearchText = searchText,
            IsActiveNullable = isActive.HasValue ? (isActive.Value ? 1 : 0) : (int?)null,
            FromDate = from?.Date,
            ToDate = to?.Date,
            PageNumber = pageNumber,
            PageSize = pageSize
        });

    public Task<ErrorOr<int>> CountAll(string? searchText, bool? isActive, DateTime? from, DateTime? to)
        => DBMA.ExecStoreScalarAsync<int>("usp_Brand_CountAll", new
        {
            SearchText = searchText,
            IsActiveNullable = isActive.HasValue ? (isActive.Value ? 1 : 0) : (int?)null,
            FromDate = from?.Date,
            ToDate = to?.Date
        });

    public Task<ErrorOr<Brand?>> GetById(Guid id)
        => DBMA.GetOneAsync<Brand>("usp_Brand_GetById", new { Id = id });

    public Task Create(Brand brand)
        => DBMA.ExecStoreAsync("usp_Brand_Create", brand);

    public Task Update(Brand brand)
        => DBMA.ExecStoreAsync("usp_Brand_Update", new
        {
            brand.Id,
            brand.Name,
            brand.LogoUrl,
            brand.Description,
            brand.IsActive,
            LastUpdatedBy = brand.LastUpdatedBy
        });

    public Task Delete(Guid id, string lastUpdatedBy)
        => DBMA.ExecStoreAsync("usp_Brand_Delete", new { Id = id, LastUpdatedBy = lastUpdatedBy });
}
