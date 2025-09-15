using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IPositionRepository
{
    Task<ErrorOr<List<Position>>> GetAll(int pageNumber, int pageSize, string? searchText);
    Task<ErrorOr<int>> CountAll(string? searchText);
    Task<ErrorOr<Position?>> GetById(Guid id);
    Task Create(Position position);
    Task Update(Position position);
    Task Delete(Guid id, string lastUpdatedBy);
    Task<ErrorOr<List<LookupVm>>> GetCombobox();
}
