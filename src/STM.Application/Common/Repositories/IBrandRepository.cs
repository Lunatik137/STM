using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories;

public interface IBrandRepository
{
    Task<ErrorOr<List<Brand>>> GetAll(int pageNumber, int pageSize, string? searchText, bool? isActive, DateTime? from, DateTime? to);
    Task<ErrorOr<int>> CountAll(string? searchText, bool? isActive, DateTime? from, DateTime? to);
    Task<ErrorOr<Brand?>> GetById(Guid id);
    Task Create(Brand brand);
    Task Update(Brand brand);
    Task Delete(Guid id, string lastUpdatedBy);
}
