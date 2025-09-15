using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using BSS;
using ErrorOr;
using BSSA.Common.Data;
using STM.Application.Common.Contracts;

namespace STM.Infrastructure.Repositories;

public class PositionRepository : IPositionRepository
{
    public Task<ErrorOr<List<Position>>> GetAll(int pageNumber, int pageSize, string? searchText)
    {
        return DBMA.GetListAsync<Position>(
             "usp_Position_GetAll",
             new
             {
                 PageNumber = pageNumber,
                 PageSize = pageSize,
                 SearchText = searchText
             }
         );
    }

    public Task<ErrorOr<int>> CountAll(string? searchText)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_Position_CountAll", new { SearchText = searchText });
    }

    public Task<ErrorOr<Position?>> GetById(Guid id)
    {
        return DBMA.GetOneAsync<Position>("usp_Position_GetById", new { Id = id });
    }

    public Task Create(Position position)
    {
        return DBMA.ExecStoreAsync("usp_Position_Insert", position);
    }

    public Task Update(Position position)
    {
        return DBMA.ExecStoreAsync("usp_Position_Update", position);
    }

    public Task Delete(Guid id, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_Position_Delete", new
        {
            ID = id,
            LastUpdatedBy = lastUpdatedBy
        });
    }

    public async Task<ErrorOr<List<LookupVm>>> GetCombobox()
    {
        var result = await DBMA.GetListAsync<Position>("usp_Position_GetCombobox");
        if(result.IsError)
            return result.Errors;
        var lookupList = result.Value.Select(p => new LookupVm(p.Id.ToString(), p.Name)).ToList();

        return lookupList;
    }
}
