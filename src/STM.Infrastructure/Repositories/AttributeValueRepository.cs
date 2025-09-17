using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class AttributeValueRepository() : IAttributeValueRepository
{
    public Task<ErrorOr<List<AttributeValue>>> GetAll(Guid? id, int pageNumber, int pageSize, string? searchText)
    {
        return DBMA.GetListAsync<AttributeValue>(
             "usp_AttributeValue_GetAll",
             new
             {
                 AttributeId = id,
                 Val = searchText,
                 PageNumber = pageNumber,
                 PageSize = pageSize
             }
         );
    }

    public Task<ErrorOr<int>> CountAll(Guid? id, string? searchText)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_AttributeValue_CountAll", new { AttributeId = id, Val = searchText });
    }

    public Task<ErrorOr<AttributeValue?>> GetById(Guid id)
    {
        return DBMA.GetOneAsync<AttributeValue>("usp_AttributeValue_GetById", new { Id = id });
    }

    public Task Create(AttributeValue attributeval)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Insert", attributeval);
    }

    public Task Update(AttributeValue attributeval)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Update", attributeval);
    }

    public Task Delete(Guid id, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Delete", new
        {
            ID = id,
            LastUpdatedBy = lastUpdatedBy
        });
    }

    public async Task<ErrorOr<List<LookupVm>>> GetCombobox(Guid? attributeId = null)
    {
        var result = await DBMA.GetListAsync<AttributeValue>(
            "usp_AttributeValue_GetCombobox",
            new { AttributeId = attributeId });

        if (result.IsError) return result.Errors;

        var lookupList = result.Value
            .Select(p => new LookupVm(p.Id.ToString(), p.Val))
            .ToList();

        return lookupList;
    }

}
